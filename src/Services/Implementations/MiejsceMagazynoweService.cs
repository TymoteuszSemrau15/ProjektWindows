
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Services.Implementations;

public class MiejsceMagazynoweService : IMiejsceMagazynoweService
{
    private readonly IGenericRepository<MiejsceMagazynowe> _miejsca;
    private readonly IGenericRepository<Magazyn> _magazyny;

    public MiejsceMagazynoweService(
        IGenericRepository<MiejsceMagazynowe> miejsca,
        IGenericRepository<Magazyn> magazyny)
    {
        _miejsca = miejsca;
        _magazyny = magazyny;
    }

    public async Task<int> UtworzAsync(UtworzMiejsceRequest request)
    {
        if (await _magazyny.GetByIdAsync(request.MagazynId) is null)
            throw new ValidationException("Podany magazyn nie istnieje.");

        if (string.IsNullOrWhiteSpace(request.Kod))
            throw new ValidationException("Kod miejsca jest wymagany.");

        if (request.DlugoscCm <= 0 ||
            request.SzerokoscCm <= 0 ||
            request.WysokoscCm <= 0)
        {
            throw new ValidationException("Wymiary miejsca muszą być większe od zera.");
        }

        var miejsce = new MiejsceMagazynowe
        {
            MagazynId = request.MagazynId,
            Kod = request.Kod.Trim(),
            DlugoscCm = request.DlugoscCm,
            SzerokoscCm = request.SzerokoscCm,
            WysokoscCm = request.WysokoscCm
        };

        await _miejsca.AddAsync(miejsce);
        await _miejsca.SaveChangesAsync();

        return miejsce.Id;
    }

    public async Task<List<MiejsceWidok>> ListujAsync()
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

    public async Task<List<MagazynWidok>> ListujMagazynyAsync()
    {
        var lista = await _magazyny.GetAllAsync();

        return lista
            .Select(m => new MagazynWidok(m.Id, m.Nazwa))
            .OrderBy(m => m.Nazwa)
            .ToList();
    }

    public async Task<MagazynWidok> NowyMagazynAsync(NowyMagazynRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Nazwa))
            throw new ValidationException("Nazwa magazynu jest wymagana.");

        var magazyn = new Magazyn
        {
            Nazwa = request.Nazwa.Trim()
        };

        await _magazyny.AddAsync(magazyn);
        await _magazyny.SaveChangesAsync();

        return new MagazynWidok(magazyn.Id, magazyn.Nazwa);
    }
}
