using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;

namespace MagazynProjekt.Services.Implementations;

public class BlokadaService : IBlokadaService
{
    private readonly IBlokadaRepository _blokady;
    private readonly IGenericRepository<Towar> _towary;
    private readonly IDziennikOperacjiRepository _dziennik;

    public BlokadaService(
        IBlokadaRepository blokady,
        IGenericRepository<Towar> towary,
        IDziennikOperacjiRepository dziennik)
    {
        _blokady = blokady;
        _towary = towary;
        _dziennik = dziennik;
    }

    public async Task<BlokadaWidok> ZalozAsync(ZalozBlokadeRequest request)
    {
        var towar = await _towary.GetByIdAsync(request.TowarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");

        if (request.DataDo < request.DataOd)
            throw new ValidationException("Data 'do' nie może być wcześniejsza niż data 'od'.");
        if (string.IsNullOrWhiteSpace(request.Notatka))
            throw new ValidationException("Notatka blokująca jest polem obowiązkowym.");

        // Sprawdzenie nakładających się aktywnych blokad (również w warstwie aplikacji)
        var nakladajace = await _blokady.FindAsync(b =>
            b.TowarId == request.TowarId
            && b.DataZdjecia == null
            && b.DataOd <= request.DataDo
            && b.DataDo >= request.DataOd);

        if (nakladajace.Any())
            throw new ConflictException("Towar ma już aktywną blokadę w nakładającym się okresie.");

        var blokada = new Blokada
        {
            TowarId = request.TowarId,
            DataOd = request.DataOd,
            DataDo = request.DataDo,
            Notatka = request.Notatka,
            ZalozylId = request.ZalozylId,
            DataZalozenia = DateTimeOffset.UtcNow
        };

        try
        {
            await _blokady.AddAsync(blokada);
            await _blokady.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // EXCLUDE USING gist w bazie odrzuci nakładające się okresy przy wyścigu
            throw new ConflictException("Nie udało się założyć blokady – nakładający się okres z istniejącą blokadą.");
        }

        await _dziennik.ZapiszAsync(request.ZalozylId, "ZALOZENIE_BLOKADY", "blokada", blokada.Id,
            $"Zablokowano towar {towar.Nazwa} od {blokada.DataOd:yyyy-MM-dd} do {blokada.DataDo:yyyy-MM-dd}.");

        return Mapuj(blokada, towar.Nazwa);
    }

    public async Task<BlokadaWidok> ZdejmijAsync(int towarId, ZdejmijBlokadeRequest request)
    {
        var towar = await _towary.GetByIdAsync(towarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");

        var blokada = await _blokady.GetAktywnaDlaTowaruAsync(towarId)
            ?? throw new NotFoundException("Towar nie ma aktywnej blokady.");

        if (string.IsNullOrWhiteSpace(request.PowodZdjecia))
            throw new ValidationException("Powód zdjęcia blokady jest polem obowiązkowym.");

        blokada.DataZdjecia = DateTimeOffset.UtcNow;
        blokada.PowodZdjecia = request.PowodZdjecia;
        blokada.ZdjalId = request.ZdjalId;
        await _blokady.SaveChangesAsync();

        await _dziennik.ZapiszAsync(request.ZdjalId, "ZDJECIE_BLOKADY", "blokada", blokada.Id,
            $"Zdjęto blokadę towaru {towar.Nazwa}. Powód: {request.PowodZdjecia}.");

        return Mapuj(blokada, towar.Nazwa);
    }

    public async Task<List<BlokadaWidok>> GetHistoriaAsync(int towarId)
    {
        var towar = await _towary.GetByIdAsync(towarId)
            ?? throw new NotFoundException("Nie znaleziono towaru.");
        var historia = await _blokady.GetHistoriaDlaTowaruAsync(towarId);
        return historia.Select(b => Mapuj(b, towar.Nazwa)).ToList();
    }

    private static BlokadaWidok Mapuj(Blokada b, string towarNazwa) =>
        new(b.Id, towarNazwa, b.DataOd, b.DataDo, b.Notatka, b.JestAktywna, b.DataZdjecia, b.PowodZdjecia);
}