using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Services.Implementations;

public class SprzedazService : ISprzedazService
{
    private readonly AppDbContext _context;
    private readonly ISprzedazRepository _sprzedaze;
    private readonly IPartiaRepository _partie;
    private readonly IGenericRepository<Towar> _towary;
    private readonly IGenericRepository<Klient> _klienci;
    private readonly IGenericRepository<Blokada> _blokady;
    private readonly IDziennikOperacjiRepository _dziennik;

    public SprzedazService(
        AppDbContext context,
        ISprzedazRepository sprzedaze,
        IPartiaRepository partie,
        IGenericRepository<Towar> towary,
        IGenericRepository<Klient> klienci,
        IGenericRepository<Blokada> blokady,
        IDziennikOperacjiRepository dziennik)
    {
        _context = context;
        _sprzedaze = sprzedaze;
        _partie = partie;
        _towary = towary;
        _klienci = klienci;
        _blokady = blokady;
        _dziennik = dziennik;
    }

    public async Task<SprzedazWidok> ZrealizujSprzedazAsync(UtworzSprzedazRequest request)
    {
        if (!request.Pozycje.Any())
            throw new ValidationException("Sprzedaż musi zawierać co najmniej jedną pozycję.");
        if (!Enum.TryParse<TypPlatnosci>(request.TypPlatnosci, out var typPlatnosci))
            throw new ValidationException("Nieprawidłowy typ płatności.");

        var klient = await _klienci.GetByIdAsync(request.KlientId)
            ?? throw new NotFoundException("Nie znaleziono klienta.");

        // Cały proces (weryfikacja -> wydanie z partii -> faktura) jako jedna transakcja atomowa
        await using var transakcja = await _context.Database.BeginTransactionAsync();
        try
        {
            var dzisiaj = DateOnly.FromDateTime(DateTime.UtcNow);
            var pozycjeSprzedazy = new List<PozycjaSprzedazy>();
            decimal sumaNetto = 0, sumaVat = 0;

            foreach (var pozycjaReq in request.Pozycje)
            {
                var towar = await _towary.GetByIdAsync(pozycjaReq.TowarId)
                    ?? throw new NotFoundException($"Nie znaleziono towaru {pozycjaReq.TowarId}.");

                // Blokada aktywna tylko gdy nie zdjęta i bieżąca data w okresie DataOd–DataDo
                var aktywnaBlokada = await _blokady.FindAsync(b =>
                    b.TowarId == towar.Id
                    && b.DataZdjecia == null
                    && b.DataOd <= dzisiaj
                    && b.DataDo >= dzisiaj);

                if (aktywnaBlokada.Any())
                    throw new ConflictException($"Towar '{towar.Nazwa}' jest zablokowany i nie może zostać sprzedany.");

                var partieFefo = (await _partie.GetDostepnePartieFefoAsync(towar.Id))
                    .Where(p => p.DataWaznosci >= dzisiaj) // pomijamy przeterminowane
                    .ToList();

                var dostepneLacznie = partieFefo.Sum(p => p.Stany.Sum(s => s.Ilosc));
                if (dostepneLacznie < pozycjaReq.Ilosc)
                    throw new ConflictException(
                        $"Niewystarczający stan towaru '{towar.Nazwa}': dostępne {dostepneLacznie}, żądane {pozycjaReq.Ilosc}.");

                var doWydania = pozycjaReq.Ilosc;
                foreach (var partia in partieFefo)
                {
                    if (doWydania == 0) break;
                    foreach (var stan in partia.Stany.Where(s => s.Ilosc > 0))
                    {
                        if (doWydania == 0) break;
                        var ileZTegoMiejsca = Math.Min(stan.Ilosc, doWydania);
                        stan.Ilosc -= ileZTegoMiejsca;
                        doWydania -= ileZTegoMiejsca;

                        var cenaNetto = towar.CenaSprzedazyNetto;
                        pozycjeSprzedazy.Add(new PozycjaSprzedazy
                        {
                            TowarId = towar.Id,
                            PartiaId = partia.Id,
                            MiejsceId = stan.MiejsceId,
                            Ilosc = ileZTegoMiejsca,
                            CenaNetto = cenaNetto,
                            StawkaVat = towar.StawkaVat,
                            CenaZakupu = partia.CenaZakupu
                        });

                        sumaNetto += cenaNetto * ileZTegoMiejsca;
                        sumaVat += cenaNetto * ileZTegoMiejsca * (towar.StawkaVat / 100m);
                    }
                }
            }

            var rabat = klient.RabatProcent / 100m;
            sumaNetto = Math.Round(sumaNetto * (1 - rabat), 2);
            sumaVat = Math.Round(sumaVat * (1 - rabat), 2);
            var sumaBrutto = sumaNetto + sumaVat;

            var sprzedaz = new Sprzedaz
            {
                KlientId = klient.Id,
                PracownikId = request.PracownikId,
                DataSprzedazy = DateTimeOffset.UtcNow,
                TypPlatnosci = typPlatnosci,
                RabatProcent = klient.RabatProcent,
                SumaNetto = sumaNetto,
                SumaVat = sumaVat,
                SumaBrutto = sumaBrutto,
                Pozycje = pozycjeSprzedazy
            };
            _context.Sprzedaze.Add(sprzedaz);
            await _context.SaveChangesAsync(); // potrzebujemy Id sprzedazy pod fakturę

            var numerFaktury = await _sprzedaze.NastepnyNumerFakturyAsync();
            var faktura = new Faktura
            {
                NumerFaktury = numerFaktury,
                SprzedazId = sprzedaz.Id,
                DataWystawienia = DateTimeOffset.UtcNow,
                SumaNetto = sumaNetto,
                SumaVat = sumaVat,
                SumaBrutto = sumaBrutto
            };
            _context.Faktury.Add(faktura);
            await _context.SaveChangesAsync();

            await transakcja.CommitAsync();

            await _dziennik.ZapiszAsync(request.PracownikId, "SPRZEDAZ", "sprzedaz", sprzedaz.Id,
                $"Sprzedaż na rzecz klienta {klient.Nazwa}, faktura {numerFaktury}, brutto {sumaBrutto:F2}.");

            // Bezpieczne mapowanie bez .Result
            var pozycjeWidok = new List<PozycjaSprzedazyWidok>();
            foreach (var p in pozycjeSprzedazy)
            {
                var t = await _towary.GetByIdAsync(p.TowarId);
                pozycjeWidok.Add(new PozycjaSprzedazyWidok(
                    t!.Nazwa, p.Ilosc, p.CenaNetto, p.StawkaVat));
            }

            return new SprzedazWidok(
                sprzedaz.Id, faktura.NumerFaktury, sprzedaz.DataSprzedazy,
                sumaNetto, sumaVat, sumaBrutto,
                pozycjeWidok);
        }
        catch
        {
            await transakcja.RollbackAsync();
            throw;
        }
    }
}