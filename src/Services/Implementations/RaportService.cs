using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;

namespace MagazynProjekt.Services.Implementations;

public class RaportService : IRaportService
{
    private readonly ISprzedazRepository _sprzedaze;
    private readonly IDostawaRepository _dostawy;

    public RaportService(ISprzedazRepository sprzedaze, IDostawaRepository dostawy)
    {
        _sprzedaze = sprzedaze;
        _dostawy = dostawy;
    }

    public async Task<List<WierszRaportuSprzedazy>> RaportSprzedazyAsync(RaportSprzedazyRequest request)
    {
        if (request.DataOd > request.DataDo)
            throw new ValidationException("Data 'od' nie może być późniejsza niż data 'do'.");

        var sprzedaze = await _sprzedaze.GetWOkresieAsync(request.DataOd, request.DataDo);

        if (request.GrupujPo.Equals("klienci", StringComparison.OrdinalIgnoreCase))
        {
            return sprzedaze.GroupBy(s => s.Klient.Nazwa)
                .Select(g => new WierszRaportuSprzedazy(g.Key, g.Count(), g.Sum(s => s.SumaBrutto), null))
                .OrderByDescending(w => w.Wartosc)
                .ToList();
        }

        // domyślnie: po produktach
        return sprzedaze.SelectMany(s => s.Pozycje)
            .GroupBy(p => p.Towar.Nazwa)
            .Select(g => new WierszRaportuSprzedazy(
                g.Key,
                g.Sum(p => p.Ilosc),
                g.Sum(p => p.Ilosc * p.CenaNetto),
                g.Sum(p => p.Ilosc * (p.CenaNetto - p.CenaZakupu))))
            .OrderByDescending(w => w.Wartosc)
            .ToList();
    }

    public async Task<List<WierszRaportuDostaw>> RaportDostawAsync(RaportDostawRequest request)
    {
        if (request.DataOd > request.DataDo)
            throw new ValidationException("Data 'od' nie może być późniejsza niż data 'do'.");

        var dostawy = await _dostawy.GetZatwierdzoneWOkresieAsync(request.DataOd, request.DataDo);

        return request.GrupujPo.ToLower() switch
        {
            "dostawcy" => dostawy.GroupBy(d => d.Dostawca.Nazwa)
                .Select(g => new WierszRaportuDostaw(g.Key, g.Count(), g.SelectMany(d => d.Pozycje).Sum(p => p.Ilosc * p.CenaZakupu)))
                .OrderByDescending(w => w.Wartosc).ToList(),

            "pracownik" => dostawy.GroupBy(d => $"{d.Pracownik.Imie} {d.Pracownik.Nazwisko}")
                .Select(g => new WierszRaportuDostaw(g.Key, g.Count(), g.SelectMany(d => d.Pozycje).Sum(p => p.Ilosc * p.CenaZakupu)))
                .OrderByDescending(w => w.Wartosc).ToList(),

            _ => dostawy.SelectMany(d => d.Pozycje)
                .GroupBy(p => p.Towar.Nazwa)
                .Select(g => new WierszRaportuDostaw(g.Key, g.Sum(p => p.Ilosc), g.Sum(p => p.Ilosc * p.CenaZakupu)))
                .OrderByDescending(w => w.Wartosc).ToList(),
        };
    }
}