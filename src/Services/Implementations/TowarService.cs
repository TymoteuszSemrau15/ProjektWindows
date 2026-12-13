
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;

namespace MagazynProjekt.Services.Implementations;

public class TowarService : ITowarService
{
    private readonly ITowarRepository _towary;
    private readonly IGenericRepository<Producent> _producenci;
    private readonly IDziennikOperacjiRepository _dziennik;

    public TowarService(
        ITowarRepository towary,
        IGenericRepository<Producent> producenci,
        IDziennikOperacjiRepository dziennik)
    {
        _towary = towary;
        _producenci = producenci;
        _dziennik = dziennik;
    }

    private static void WalidujWymiary(
        decimal dlugosc,
        decimal szerokosc,
        decimal wysokosc)
    {
        if (dlugosc <= 0 || szerokosc <= 0 || wysokosc <= 0)
            throw new ValidationException(
                "Wszystkie wymiary towaru muszą być większe od zera.");

        if (dlugosc > 100000 || szerokosc > 100000 || wysokosc > 100000)
            throw new ValidationException("Podane wymiary są zbyt duże.");
    }

    private static void UstawWymiary(
        Towar towar,
        decimal dlugosc,
        decimal szerokosc,
        decimal wysokosc)
    {
        WalidujWymiary(dlugosc, szerokosc, wysokosc);

        towar.DlugoscCm = dlugosc;
        towar.SzerokoscCm = szerokosc;
        towar.WysokoscCm = wysokosc;
    }

    public async Task UstawAtrybutyAsync(
        int towarId,
        UstawAtrybutyTowaruRequest request,
        int pracownikId)
    {
        var towar = await _towary.GetByIdAsync(towarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");

        if (await _producenci.GetByIdAsync(request.ProducentId) is null)
            throw new ValidationException("Podany producent nie istnieje.");

        if (string.IsNullOrWhiteSpace(request.Nazwa))
            throw new ValidationException("Nazwa towaru jest wymagana.");

        if (request.RodzajId <= 0)
            throw new ValidationException("Wybierz prawidłowy rodzaj towaru.");

        if (request.CenaSprzedazyNetto <= 0)
            throw new ValidationException("Cena sprzedaży musi być większa od zera.");

        if (request.StawkaVat < 0 || request.StawkaVat > 100)
            throw new ValidationException("Nieprawidłowa stawka VAT.");

        if (request.OkresWaznosciDni <= 0)
            throw new ValidationException("Okres ważności musi być większy od zera.");

        if (request.MinimalnyStan < 0)
            throw new ValidationException("Minimalny stan nie może być ujemny.");

        if (request.MarzaProcent < 0)
            throw new ValidationException("Marża nie może być ujemna.");

        UstawWymiary(
            towar,
            request.DlugoscCm,
            request.SzerokoscCm,
            request.WysokoscCm);

        towar.ProducentId = request.ProducentId;
        towar.RodzajId = request.RodzajId;
        towar.Nazwa = request.Nazwa.Trim();
        towar.OkresWaznosciDni = request.OkresWaznosciDni;
        towar.CenaSprzedazyNetto = request.CenaSprzedazyNetto;
        towar.StawkaVat = request.StawkaVat;
        towar.MinimalnyStan = request.MinimalnyStan;
        towar.MarzaProcent = request.MarzaProcent;

        // Kod kreskowy pozostaje bez zmian.

        await _towary.SaveChangesAsync();

        await _dziennik.ZapiszAsync(
            pracownikId,
            "AKTUALIZACJA_ATRYBUTOW_TOWARU",
            "towar",
            towar.Id);
    }

    public async Task DeaktywujAsync(int towarId, int pracownikId)
    {
        var towar = await _towary.GetByIdAsync(towarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");

        if (!towar.Aktywny)
            throw new ValidationException("Ten towar jest już nieaktywny.");

        towar.Aktywny = false;

        await _towary.SaveChangesAsync();

        await _dziennik.ZapiszAsync(
            pracownikId,
            "DEZAKTYWACJA_TOWARU",
            "towar",
            towar.Id);
    }

    public async Task<UtworzonyTowarWidok> UtworzAsync(
        UtworzTowarRequest request,
        int pracownikId)
    {
        if (await _producenci.GetByIdAsync(request.ProducentId) is null)
            throw new ValidationException("Podany producent nie istnieje.");

        if (string.IsNullOrWhiteSpace(request.Nazwa))
            throw new ValidationException("Nazwa towaru jest wymagana.");

        if (request.RodzajId <= 0)
            throw new ValidationException("Wybierz prawidłowy rodzaj towaru.");

        if (request.CenaSprzedazyNetto <= 0)
            throw new ValidationException("Cena sprzedaży musi być większa od zera.");

        if (request.StawkaVat < 0 || request.StawkaVat > 100)
            throw new ValidationException("Nieprawidłowa stawka VAT.");

        if (request.OkresWaznosciDni <= 0)
            throw new ValidationException("Okres ważności musi być większy od zera.");

        if (request.MinimalnyStan < 0)
            throw new ValidationException("Minimalny stan nie może być ujemny.");

        if (request.MarzaProcent < 0)
            throw new ValidationException("Marża nie może być ujemna.");

        WalidujWymiary(
            request.DlugoscCm,
            request.SzerokoscCm,
            request.WysokoscCm);

        var towar = new Towar
        {
            ProducentId = request.ProducentId,
            RodzajId = request.RodzajId,
            Nazwa = request.Nazwa.Trim(),
            OkresWaznosciDni = request.OkresWaznosciDni,
            CenaSprzedazyNetto = request.CenaSprzedazyNetto,
            StawkaVat = request.StawkaVat,
            MinimalnyStan = request.MinimalnyStan,
            MarzaProcent = request.MarzaProcent,
            DlugoscCm = request.DlugoscCm,
            SzerokoscCm = request.SzerokoscCm,
            WysokoscCm = request.WysokoscCm,
            Aktywny = true
        };

        await _towary.AddAsync(towar);
        await _towary.SaveChangesAsync();

        towar.KodKreskowy = $"TW{towar.Id:D6}";

        await _towary.SaveChangesAsync();

        await _dziennik.ZapiszAsync(
            pracownikId,
            "UTWORZENIE_TOWARU",
            "towar",
            towar.Id);

        return new UtworzonyTowarWidok(towar.Id, towar.KodKreskowy);
    }

    public async Task<TowarSzczegolyWidok> GetSzczegolyAsync(int towarId)
    {
        var t = _towary.QueryZPowiazaniami()
            .FirstOrDefault(x => x.Id == towarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");

        var aktywneBlokady = t.Blokady.Any(bl => bl.JestAktywna);

        var iloscDostepna = aktywneBlokady
            ? 0
            : t.Partie
                .Where(p => p.DataWaznosci >= DateOnly.FromDateTime(DateTime.UtcNow))
                .SelectMany(p => p.Stany)
                .Sum(s => s.Ilosc);

        var najblizszaWaznosc = t.Partie
            .Where(p => p.Stany.Sum(s => s.Ilosc) > 0)
            .Select(p => (DateOnly?)p.DataWaznosci)
            .OrderBy(d => d)
            .FirstOrDefault();

        var miejsce = t.Partie
            .SelectMany(p => p.Stany)
            .Where(s => s.Ilosc > 0)
            .Select(s => s.Miejsce.Kod)
            .FirstOrDefault();

        return new TowarSzczegolyWidok(
            t.Id,
            t.Nazwa,
            t.ProducentId,
            t.Producent.Nazwa,
            t.RodzajId,
            t.Rodzaj.Nazwa,
            t.KodKreskowy,
            t.CenaSprzedazyNetto,
            t.StawkaVat,
            t.MarzaProcent,
            t.OkresWaznosciDni,
            t.MinimalnyStan,
            iloscDostepna,
            najblizszaWaznosc,
            miejsce,
            t.DlugoscCm,
            t.SzerokoscCm,
            t.WysokoscCm,
            t.ObjetoscJednostkowaCm3);
    }

    public async Task<List<TowarWyszukanyWidok>> WyszukajAsync(
        KryteriaWyszukiwaniaTowaru k)
    {
        var query = _towary.QueryZPowiazaniami()
            .Where(t => t.Aktywny)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(k.Fraza))
        {
            var fraza = k.Fraza.Trim().ToLower();

            query = query.Where(t =>
                t.Nazwa.ToLower().Contains(fraza) ||
                t.Producent.Nazwa.ToLower().Contains(fraza));
        }

        var lista = query.ToList();

        var wynik = lista.Select(t =>
        {
            var aktywneBlokady = t.Blokady.Any(bl => bl.JestAktywna);

            var iloscDostepna = aktywneBlokady
                ? 0
                : t.Partie
                    .Where(p => p.DataWaznosci >= DateOnly.FromDateTime(DateTime.UtcNow))
                    .SelectMany(p => p.Stany)
                    .Sum(s => s.Ilosc);

            var najblizszaWaznosc = t.Partie
                .Where(p => p.Stany.Sum(s => s.Ilosc) > 0)
                .Select(p => (DateOnly?)p.DataWaznosci)
                .OrderBy(d => d)
                .FirstOrDefault();

            var miejsce = t.Partie
                .SelectMany(p => p.Stany)
                .Where(s => s.Ilosc > 0)
                .Select(s => s.Miejsce.Kod)
                .FirstOrDefault();

            return new TowarWyszukanyWidok(
                t.Id,
                t.Nazwa,
                t.Producent.Nazwa,
                t.Rodzaj.Nazwa,
                t.CenaSprzedazyNetto,
                t.MarzaProcent,
                iloscDostepna,
                najblizszaWaznosc,
                miejsce);
        });

        wynik = k.SortujPo.ToLower() switch
        {
            "cena" => k.Malejaco
                ? wynik.OrderByDescending(w => w.CenaSprzedazyNetto)
                : wynik.OrderBy(w => w.CenaSprzedazyNetto),

            "marza" => k.Malejaco
                ? wynik.OrderByDescending(w => w.MarzaProcent)
                : wynik.OrderBy(w => w.MarzaProcent),

            "data_waznosci" => k.Malejaco
                ? wynik.OrderByDescending(w => w.NajblizszaDataWaznosci)
                : wynik.OrderBy(w => w.NajblizszaDataWaznosci),

            "producent_nazwa" or "producent" => k.Malejaco
                ? wynik.OrderByDescending(w => w.Producent)
                : wynik.OrderBy(w => w.Producent),

            "rodzaj" => k.Malejaco
                ? wynik.OrderByDescending(w => w.Rodzaj)
                : wynik.OrderBy(w => w.Rodzaj),

            "id" => k.Malejaco
                ? wynik.OrderByDescending(w => w.Id)
                : wynik.OrderBy(w => w.Id),

            _ => k.Malejaco
                ? wynik.OrderByDescending(w => w.Nazwa)
                : wynik.OrderBy(w => w.Nazwa)
        };

        return await Task.FromResult(wynik.ToList());
    }

    public async Task<List<EwidencjaIlosciowaWidok>> GetEwidencjeIlosciowaAsync()
    {
        var towary = _towary.QueryZPowiazaniami()
            .Where(t => t.Aktywny)
            .ToList();

        var dzisiaj = DateOnly.FromDateTime(DateTime.UtcNow);

        return await Task.FromResult(towary.Select(t =>
        {
            var aktywnaBlokada = t.Blokady.Any(bl => bl.JestAktywna);

            var stanEwidencyjny = t.Partie
                .SelectMany(p => p.Stany)
                .Sum(s => s.Ilosc);

            var stanPrzeterminowany = t.Partie
                .Where(p => p.DataWaznosci < dzisiaj)
                .SelectMany(p => p.Stany)
                .Sum(s => s.Ilosc);

            var stanZablokowany = aktywnaBlokada
                ? stanEwidencyjny - stanPrzeterminowany
                : 0;

            var stanDostepny = aktywnaBlokada
                ? 0
                : stanEwidencyjny - stanPrzeterminowany;

            return new EwidencjaIlosciowaWidok(
                t.Id,
                t.Nazwa,
                stanEwidencyjny,
                stanZablokowany,
                stanPrzeterminowany,
                stanDostepny);
        }).ToList());
    }

    public async Task<List<EwidencjaWartosciowaWidok>> GetEwidencjeWartosciowaAsync()
    {
        var towary = _towary.QueryZPowiazaniami()
            .Where(t => t.Aktywny)
            .ToList();

        var wynik = new List<EwidencjaWartosciowaWidok>();

        foreach (var t in towary)
        {
            var wartosc = t.Partie.Sum(p =>
                p.Stany.Sum(s => s.Ilosc) * p.CenaZakupu);

            if (wartosc > 0)
                wynik.Add(new EwidencjaWartosciowaWidok(
                    "Towar", t.Nazwa, wartosc));
        }

        foreach (var grupa in towary.GroupBy(t => t.Producent.Nazwa))
        {
            var wartosc = grupa.Sum(t =>
                t.Partie.Sum(p => p.Stany.Sum(s => s.Ilosc) * p.CenaZakupu));

            if (wartosc > 0)
                wynik.Add(new EwidencjaWartosciowaWidok(
                    "Producent", grupa.Key, wartosc));
        }

        var razem = towary.Sum(t =>
            t.Partie.Sum(p => p.Stany.Sum(s => s.Ilosc) * p.CenaZakupu));

        wynik.Add(new EwidencjaWartosciowaWidok(
            "Magazyn", "CAŁY MAGAZYN", razem));

        return await Task.FromResult(wynik);
    }
}
