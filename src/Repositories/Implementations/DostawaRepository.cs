using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class DostawaRepository : GenericRepository<Dostawa>, IDostawaRepository
{
    public DostawaRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Dostawa?> GetZPozycjamiAsync(int id)
    {
        return await Set
            .Include(d => d.Dostawca)
            .Include(d => d.Pozycje)
            .ThenInclude(p => p.Towar)
            .Include(d => d.Pozycje)
            .ThenInclude(p => p.Partia)
            .ThenInclude(partia => partia!.Stany)
            .ThenInclude(stan => stan.Miejsce)
            .ThenInclude(miejsce => miejsce.Magazyn)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<List<Dostawa>> GetWszystkieAsync()
    {
        return await Set
            .Include(d => d.Dostawca)
            .Include(d => d.Pozycje)
            .OrderByDescending(d => d.DataDostawy)
            .ToListAsync();
    }

    public async Task<List<Dostawa>> GetZatwierdzoneWOkresieAsync(DateOnly od, DateOnly dol)
    {
        var odTs = od.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var doTs = dol.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return await Set
            .Include(d => d.Pozycje)
            .ThenInclude(p => p.Towar)
            .Include(d => d.Dostawca)
            .Include(d => d.Pracownik)
            .Where(d =>
                d.Status == StatusDostawy.ZATWIERDZONA &&
                d.DataZatwierdzenia >= odTs &&
                d.DataZatwierdzenia <= doTs)
            .ToListAsync();
    }
}