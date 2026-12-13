using System;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;

namespace MagazynProjekt.Services.Implementations;

public class DostawaService : IDostawaService
{
    private readonly IDostawaRepository _dostawy;
    private readonly IGenericRepository<Towar> _towary;
    private readonly IGenericRepository<PozycjaDostawy> _pozycjeDostawy;
    private readonly IGenericRepository<MiejsceMagazynowe> _miejsca;
    private readonly IGenericRepository<Partia> _partie;
    private readonly IGenericRepository<StanPartiiMiejsce> _stany;
    private readonly IDziennikOperacjiRepository _dziennik;

    public DostawaService(
        IDostawaRepository dostawy,
        IGenericRepository<Towar> towary,
        IGenericRepository<PozycjaDostawy> pozycjeDostawy,
        IGenericRepository<MiejsceMagazynowe> miejsca,
        IGenericRepository<Partia> partie,
        IGenericRepository<StanPartiiMiejsce> stany,
        IDziennikOperacjiRepository dziennik)
    {
        _dostawy = dostawy;
        _towary = towary;
        _pozycjeDostawy = pozycjeDostawy;
        _miejsca = miejsca;
        _partie = partie;
        _stany = stany;
        _dziennik = dziennik;
    }

    // ---- UC05 krok 1: utworzenie roboczej dostawy ----
    public async Task<int> UtworzDostaweAsync(UtworzDostaweRequest request)
    {
        var dostawa = new Dostawa
        {
            DostawcaId = request.DostawcaId,
            PracownikId = request.PracownikId,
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
            // Termin ważności = data produkcji + okres ważności towaru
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

    // ---- UC05 krok 5: przydział partii na miejsca (jedna partia -> wiele miejsc) ----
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

        var sumaPrzydzielona = request.Przydzialy.Sum(p => p.Ilosc);
        if (sumaPrzydzielona != pozycja.Ilosc)
            throw new ValidationException(
                $"Suma przydzielonych ilości ({sumaPrzydzielona}) musi być równa ilości pozycji ({pozycja.Ilosc}).");

        foreach (var przydzial in request.Przydzialy)
        {
            var miejsce = await _miejsca.GetByIdAsync(przydzial.MiejsceId)
                ?? throw new NotFoundException($"Nie znaleziono miejsca magazynowego {przydzial.MiejsceId}.");

            var zajete = (await _stany.FindAsync(s => s.MiejsceId == miejsce.Id)).Sum(s => s.Ilosc);
            if (zajete + przydzial.Ilosc > miejsce.Pojemnosc)
                throw new ConflictException(
                    $"Brak wolnego miejsca w {miejsce.Kod}: wolne {miejsce.Pojemnosc - zajete}, żądane {przydzial.Ilosc}.");
        }

        // Partia powstaje raz dla danej pozycji dostawy (relacja 1:1), stan rozkładamy na wiele miejsc.
        var partia = (await _partie.FindAsync(p => p.PozycjaDostawyId == pozycja.Id)).FirstOrDefault();
        if (partia is null)
        {
            var towar = (await _towary.GetByIdAsync(pozycja.TowarId))!;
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

            // Dodatkowe zabezpieczenie – nie przydzielamy miejsc dla towaru już przeterminowanego
            var dataWaznosci = partia.DataProdukcji.AddDays(partia.OkresWaznosciDni);
            if (dataWaznosci < DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ConflictException("Nie można przydzielić miejsca – towar jest już przeterminowany.");

            await _partie.AddAsync(partia);
            await _partie.SaveChangesAsync(); // potrzebujemy Id partii pod stan_partii_miejsce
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

    // ---- UC05 krok 6-7: zatwierdzenie dostawy (nieodwracalne) + dokument rozliczeniowy ----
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
            var przydzielono = (await _stany.FindAsync(
                s => s.Partia.PozycjaDostawyId == pozycja.Id)).Sum(s => s.Ilosc);
            if (przydzielono != pozycja.Ilosc)
                throw new ConflictException(
                    $"Pozycja {pozycja.Id} nie ma w pełni przydzielonego miejsca w magazynie ({przydzielono}/{pozycja.Ilosc}).");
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
            dostawa.Dostawca.Nazwa,
            dostawa.Status.ToString(),
            dostawa.DataDostawy,
            dostawa.Pozycje.Select(p => new PozycjaDostawyWidok(
                p.Id, p.Towar.Nazwa, p.Ilosc, p.DataProdukcji, p.CenaZakupu,
                p.StatusWeryfikacji.ToString(), p.UwagiWeryfikacji)).ToList());
    }
}