using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Algorithms;
using MagazynProjekt.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Services.Implementations;

public class DostawaService : IDostawaService
{
    private readonly IDostawaRepository _dostawy;
    private readonly IGenericRepository<Dostawca> _dostawcy;
    private readonly IGenericRepository<Towar> _towary;
    private readonly IGenericRepository<PozycjaDostawy> _pozycjeDostawy;
    private readonly IGenericRepository<MiejsceMagazynowe> _miejsca;
    private readonly IGenericRepository<Partia> _partie;
    private readonly IGenericRepository<StanPartiiMiejsce> _stany;
    private readonly IDziennikOperacjiRepository _dziennik;

    public DostawaService(
        IDostawaRepository dostawy,
        IGenericRepository<Dostawca> dostawcy,
        IGenericRepository<Towar> towary,
        IGenericRepository<PozycjaDostawy> pozycjeDostawy,
        IGenericRepository<MiejsceMagazynowe> miejsca,
        IGenericRepository<Partia> partie,
        IGenericRepository<StanPartiiMiejsce> stany,
        IDziennikOperacjiRepository dziennik)
    {
        _dostawy = dostawy;
        _dostawcy = dostawcy;
        _towary = towary;
        _pozycjeDostawy = pozycjeDostawy;
        _miejsca = miejsca;
        _partie = partie;
        _stany = stany;
        _dziennik = dziennik;
    }

    // ---- UC05 krok 1: utworzenie roboczej dostawy ----
    public async Task<int> UtworzDostaweAsync(UtworzDostaweRequest request, int pracownikId)
    {
        if (await _dostawcy.GetByIdAsync(request.DostawcaId) is null)
            throw new ValidationException("Podany dostawca nie istnieje – należy najpierw dodać go do kartoteki.");

        var dostawa = new Dostawa
        {
            DostawcaId = request.DostawcaId,
            PracownikId = pracownikId,
            DataDostawy = DateTimeOffset.UtcNow,
            Status = StatusDostawy.ROBOCZA,
            NumerRampy = request.NumerRampy,
            Kierowca = request.Kierowca,
            NrPojazdu = request.NrPojazdu
        };
        await _dostawy.AddAsync(dostawa);
        await _dostawy.SaveChangesAsync();
        return dostawa.Id;
    }

    // ---- Edycja nagłówka dostawy roboczej ----
    public async Task EdytujAsync(int dostawaId, EdytujDostaweRequest request)
    {
        var dostawa = await _dostawy.GetByIdAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można edytować.");

        if (await _dostawcy.GetByIdAsync(request.DostawcaId) is null)
            throw new ValidationException("Podany dostawca nie istnieje.");

        dostawa.DostawcaId = request.DostawcaId;
        dostawa.NumerRampy = request.NumerRampy;
        dostawa.Kierowca = request.Kierowca;
        dostawa.NrPojazdu = request.NrPojazdu;
        dostawa.Uwagi = request.Uwagi;

        await _dostawy.SaveChangesAsync();
    }

    // ---- Usunięcie całej dostawy roboczej (kaskadowo: pozycje -> partie -> stany) ----
    public async Task UsunAsync(int dostawaId)
    {
        var dostawa = await _dostawy.GetZPozycjamiAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można usunąć.");

        foreach (var pozycja in dostawa.Pozycje)
        {
            if (pozycja.Partia is not null)
            {
                foreach (var stan in pozycja.Partia.Stany.ToList())
                    _stany.Remove(stan);
                _partie.Remove(pozycja.Partia);
            }
            _pozycjeDostawy.Remove(pozycja);
        }

        _dostawy.Remove(dostawa);
        await _dostawy.SaveChangesAsync();
    }

    // ---- UC05 krok 3-4: dodanie i weryfikacja pozycji ----
    public async Task<int> DodajPozycjeAsync(int dostawaId, DodajPozycjeDostawyRequest request)
    {
        var dostawa = await _dostawy.GetByIdAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można edytować.");

        var towar = await _towary.GetByIdAsync(request.TowarId)
            ?? throw new NotFoundException("Nie znaleziono towaru w kartotece.");

        var status = StatusWeryfikacjiPozycji.OK;
        string? uwagi = null;

        if (request.DataProdukcji > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            status = StatusWeryfikacjiPozycji.BLAD;
            uwagi = "Data produkcji nie może być z przyszłości.";
        }
        else if (request.Ilosc <= 0 || request.CenaZakupu <= 0)
        {
            status = StatusWeryfikacjiPozycji.BLAD;
            uwagi = "Ilość i cena zakupu muszą być większe od zera.";
        }
        else
        {
            var dataWaznosci = request.DataProdukcji.AddDays(towar.OkresWaznosciDni);
            if (dataWaznosci < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                status = StatusWeryfikacjiPozycji.BLAD;
                uwagi = $"Towar jest już przeterminowany (data ważności: {dataWaznosci:yyyy-MM-dd}).";
            }
        }

        var pozycja = new PozycjaDostawy
        {
            DostawaId = dostawaId,
            TowarId = request.TowarId,
            Ilosc = request.Ilosc,
            DataProdukcji = request.DataProdukcji,
            CenaZakupu = request.CenaZakupu,
            StatusWeryfikacji = status,
            UwagiWeryfikacji = uwagi
        };
        await _pozycjeDostawy.AddAsync(pozycja);
        await _pozycjeDostawy.SaveChangesAsync();
        return pozycja.Id;
    }

    // ---- Usunięcie pojedynczej pozycji z dostawy roboczej ----
    public async Task UsunPozycjeAsync(int dostawaId, int pozycjaId)
    {
        var dostawa = await _dostawy.GetByIdAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można edytować.");

        var pozycja = await _pozycjeDostawy.GetByIdAsync(pozycjaId)
            ?? throw new NotFoundException("Nie znaleziono pozycji dostawy.");
        if (pozycja.DostawaId != dostawaId)
            throw new ValidationException("Pozycja nie należy do tej dostawy.");

        var partia = (await _partie.FindAsync(p => p.PozycjaDostawyId == pozycja.Id)).FirstOrDefault();
        if (partia is not null)
        {
            var stany = await _stany.FindAsync(s => s.PartiaId == partia.Id);
            foreach (var stan in stany)
                _stany.Remove(stan);
            _partie.Remove(partia);
        }

        _pozycjeDostawy.Remove(pozycja);
        await _pozycjeDostawy.SaveChangesAsync();
    }

    
    public async Task AutoPrzydzielMiejscaAsync(int dostawaId, int pozycjaDostawyId)
    {
        var dostawa = await _dostawy.GetByIdAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można edytować.");

        var pozycja = await _pozycjeDostawy.GetByIdAsync(pozycjaDostawyId)
            ?? throw new NotFoundException("Nie znaleziono pozycji dostawy.");
        if (pozycja.DostawaId != dostawaId)
            throw new ValidationException("Pozycja nie należy do tej dostawy.");
        if (pozycja.StatusWeryfikacji != StatusWeryfikacjiPozycji.OK)
            throw new ConflictException("Pozycja musi mieć status OK przed przydziałem miejsc.");

        var towar = (await _towary.GetByIdAsync(pozycja.TowarId))!;

        var jużPrzydzielone = (await _stany.FindAsync(s => s.Partia.PozycjaDostawyId == pozycja.Id)).Sum(s => s.Ilosc);
        var doPrzydzielenia = pozycja.Ilosc - jużPrzydzielone;
        if (doPrzydzielenia <= 0)
            throw new ConflictException("Pozycja ma już w pełni przydzielone miejsce.");

        var miejsca = await _miejsca.Query()
            .Include(m => m.Stany).ThenInclude(s => s.Partia).ThenInclude(p => p.Towar)
            .ToListAsync();

        var wolne = miejsca.Select(m => new WolneMiejsce(
            m.Id,
            m.PojemnoscCm3 - m.Stany.Sum(s => s.Ilosc * s.Partia.Towar.ObjetoscJednostkowaCm3)));

        var plan = MiejsceAllocator.Zaplanuj(doPrzydzielenia, towar.ObjetoscJednostkowaCm3, wolne);

        var request = new PrzydzielMiejsceRequest(
            pozycja.Id,
            plan.Select(p => new PrzydzialMiejscaDto(p.MiejsceId, p.Ilosc)).ToList());

        await PrzydzielMiejscaAsync(dostawaId, request);
    }

    // ---- UC05 krok 5: przydział partii na miejsca (ręczny, liczony objętościowo) ----
    public async Task PrzydzielMiejscaAsync(int dostawaId, PrzydzielMiejsceRequest request)
    {
        var dostawa = await _dostawy.GetByIdAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");
        if (dostawa.Status != StatusDostawy.ROBOCZA)
            throw new ConflictException("Zatwierdzonej dostawy nie można edytować.");

        var pozycja = await _pozycjeDostawy.GetByIdAsync(request.PozycjaDostawyId)
            ?? throw new NotFoundException("Nie znaleziono pozycji dostawy.");
        if (pozycja.DostawaId != dostawaId)
            throw new ValidationException("Pozycja nie należy do tej dostawy.");
        if (pozycja.StatusWeryfikacji != StatusWeryfikacjiPozycji.OK)
            throw new ConflictException("Pozycja musi mieć status OK przed przydziałem miejsc.");

        var towar = (await _towary.GetByIdAsync(pozycja.TowarId))!;

        var jużPrzydzielone = (await _stany.FindAsync(s => s.Partia.PozycjaDostawyId == pozycja.Id)).Sum(s => s.Ilosc);
        var sumaNowegoPrzydzialu = request.Przydzialy.Sum(p => p.Ilosc);
        if (jużPrzydzielone + sumaNowegoPrzydzialu != pozycja.Ilosc)
            throw new ValidationException(
                $"Suma przydziałów ({jużPrzydzielone + sumaNowegoPrzydzialu}) musi być równa ilości pozycji ({pozycja.Ilosc}). " +
                $"Przydzielono dotąd: {jużPrzydzielone}.");

        foreach (var przydzial in request.Przydzialy)
        {
            var miejsce = await _miejsca.GetByIdAsync(przydzial.MiejsceId)
                ?? throw new NotFoundException($"Nie znaleziono miejsca magazynowego {przydzial.MiejsceId}.");

            var stanyWMiejscu = await _stany.Query()
                .Where(s => s.MiejsceId == miejsce.Id)
                .Include(s => s.Partia)
                .ThenInclude(p => p.Towar)
                .ToListAsync();

            var zajeteCm3 = stanyWMiejscu.Sum(s =>
                s.Ilosc * s.Partia.Towar.ObjetoscJednostkowaCm3);
            var potrzebneCm3 = przydzial.Ilosc * towar.ObjetoscJednostkowaCm3;

            if (zajeteCm3 + potrzebneCm3 > miejsce.PojemnoscCm3)
                throw new ConflictException(
                    $"Brak wolnej przestrzeni w {miejsce.Kod}: wolne {miejsce.PojemnoscCm3 - zajeteCm3} cm³, żądane {potrzebneCm3} cm³.");
        }

        var partia = (await _partie.FindAsync(p => p.PozycjaDostawyId == pozycja.Id)).FirstOrDefault();
        if (partia is null)
        {
            partia = new Partia
            {
                TowarId = pozycja.TowarId,
                PozycjaDostawyId = pozycja.Id,
                DataProdukcji = pozycja.DataProdukcji,
                OkresWaznosciDni = towar.OkresWaznosciDni,
                CenaZakupu = pozycja.CenaZakupu,
                IloscPrzyjeta = pozycja.Ilosc,
                DataPrzyjecia = DateTimeOffset.UtcNow
            };

            var dataWaznosci = partia.DataProdukcji.AddDays(partia.OkresWaznosciDni);
            if (dataWaznosci < DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ConflictException("Nie można przydzielić miejsca – towar jest już przeterminowany.");

            await _partie.AddAsync(partia);
            await _partie.SaveChangesAsync();
        }

        foreach (var przydzial in request.Przydzialy)
        {
            var istniejacy = (await _stany.FindAsync(
                s => s.PartiaId == partia.Id && s.MiejsceId == przydzial.MiejsceId)).FirstOrDefault();
            if (istniejacy is not null)
                istniejacy.Ilosc += przydzial.Ilosc;
            else
                await _stany.AddAsync(new StanPartiiMiejsce
                {
                    PartiaId = partia.Id,
                    MiejsceId = przydzial.MiejsceId,
                    Ilosc = przydzial.Ilosc
                });
        }
        await _stany.SaveChangesAsync();
    }

    // ---- UC05 krok 6-7: zatwierdzenie dostawy (nieodwracalne) ----
    public async Task<DostawaWidok> ZatwierdzAsync(int dostawaId, ZatwierdzDostaweRequest request, int pracownikId)
    {
        var dostawa = await _dostawy.GetZPozycjamiAsync(dostawaId)
            ?? throw new NotFoundException("Nie znaleziono dostawy.");

        if (dostawa.Status == StatusDostawy.ZATWIERDZONA)
            throw new ConflictException("Dostawa jest już zatwierdzona.");
        if (!dostawa.Pozycje.Any())
            throw new ValidationException("Dostawa nie zawiera żadnych pozycji.");
        if (dostawa.Pozycje.Any(p => p.StatusWeryfikacji != StatusWeryfikacjiPozycji.OK))
            throw new ConflictException("Wszystkie pozycje muszą mieć zakończoną, poprawną weryfikację (status OK).");

        foreach (var pozycja in dostawa.Pozycje)
        {
            var przydzielono = pozycja.Partia?.Stany.Sum(s => s.Ilosc) ?? 0;
            if (przydzielono != pozycja.Ilosc)
                throw new ConflictException(
                    $"Pozycja „{pozycja.Towar.Nazwa}” nie ma w pełni przydzielonego miejsca w magazynie ({przydzielono}/{pozycja.Ilosc}).");
        }

        dostawa.Status = StatusDostawy.ZATWIERDZONA;
        dostawa.DataZatwierdzenia = DateTimeOffset.UtcNow;
        dostawa.NumerDokumentu = $"PZ/{DateTime.UtcNow:yyyy}/{dostawaId:D6}";
        dostawa.NumerFakturyProforma = request.NumerFakturyProforma ?? dostawa.NumerFakturyProforma;

        await _dostawy.SaveChangesAsync();
        await _dziennik.ZapiszAsync(pracownikId, "ZATWIERDZENIE_DOSTAWY", "dostawa", dostawa.Id,
            $"Zatwierdzono dostawę {dostawa.NumerDokumentu} ({dostawa.Pozycje.Count} pozycji).");

        return await GetAsync(dostawaId);
    }

    
    public async Task<DostawaWidok> GetAsync(int dostawaId)
    {
        var dostawa = await _dostawy.GetZPozycjamiAsync(dostawaId)
                      ?? throw new NotFoundException("Nie znaleziono dostawy.");

        return new DostawaWidok(
            dostawa.Id,
            dostawa.NumerDokumentu,
            dostawa.DostawcaId,
            dostawa.Dostawca.Nazwa,
            dostawa.Status.ToString(),
            dostawa.DataDostawy,
            dostawa.NumerRampy,
            dostawa.Kierowca,
            dostawa.NrPojazdu,
            dostawa.Pozycje.Select(p => new PozycjaDostawyWidok(
                p.Id,
                p.TowarId,
                p.Towar.Nazwa,
                p.Ilosc,
                p.DataProdukcji,
                p.CenaZakupu,
                p.StatusWeryfikacji.ToString(),
                p.UwagiWeryfikacji,
                p.Partia?.Stany.Sum(s => s.Ilosc) ?? 0,
                p.Partia?.Stany
                    .Select(s => new PrzydzieloneMiejsceWidok(
                        s.MiejsceId,
                        s.Miejsce.Kod,
                        s.Miejsce.Magazyn.Nazwa,
                        s.Ilosc))
                    .OrderBy(m => m.Magazyn)
                    .ThenBy(m => m.Kod)
                    .ToList()
                ?? new List<PrzydzieloneMiejsceWidok>()
            )).ToList());
    }


    public async Task<List<DostawaListaWidok>> ListujAsync()
    {
        var lista = await _dostawy.GetWszystkieAsync();
        return lista.Select(d => new DostawaListaWidok(
            d.Id, d.NumerDokumentu, d.Dostawca.Nazwa, d.Status.ToString(), d.DataDostawy, d.Pozycje.Count)).ToList();
    }

    public async Task<List<DostawcaWidok>> GetDostawcyAsync()
    {
        var lista = await _dostawcy.GetAllAsync();
        return lista.Select(d => new DostawcaWidok(d.Id, d.Nazwa, d.Nip)).OrderBy(d => d.Nazwa).ToList();
    }

    public async Task<DostawcaWidok> NowyDostawcaAsync(NowyDostawcaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nazwa) || string.IsNullOrWhiteSpace(request.Nip))
            throw new ValidationException("Nazwa i NIP dostawcy są wymagane.");

        var dostawca = new Dostawca
        {
            Nazwa = request.Nazwa.Trim(),
            Nip = request.Nip.Trim(),
            Adres = request.Adres,
            Telefon = request.Telefon,
            Email = request.Email
        };
        await _dostawcy.AddAsync(dostawca);
        await _dostawcy.SaveChangesAsync();
        return new DostawcaWidok(dostawca.Id, dostawca.Nazwa, dostawca.Nip);
    }

    
    public async Task<List<MiejsceWidok>> GetWolneMiejscaAsync()
    {
        var miejsca = await _miejsca.Query()
            .Include(m => m.Magazyn)
            .Include(m => m.Stany)
            .ThenInclude(s => s.Partia)
            .ThenInclude(p => p.Towar)
            .ToListAsync();

        return miejsca.Select(m =>
            {
                var zajete = m.Stany.Sum(s =>
                    s.Ilosc * s.Partia.Towar.ObjetoscJednostkowaCm3);

                var towary = m.Stany
                    .GroupBy(s => new
                    {
                        s.Partia.TowarId,
                        s.Partia.Towar.Nazwa
                    })
                    .Select(g => new TowarWMiejscuWidok(
                        g.Key.TowarId,
                        g.Key.Nazwa,
                        g.Sum(s => s.Ilosc)))
                    .OrderBy(t => t.Towar)
                    .ToList();

                return new MiejsceWidok(
                    m.Id,
                    m.Kod,
                    m.Magazyn.Nazwa,
                    m.PojemnoscCm3,
                    zajete,
                    m.PojemnoscCm3 - zajete,
                    towary);
            })
            .OrderBy(m => m.Magazyn)
            .ThenBy(m => m.Kod)
            .ToList();
    }

}