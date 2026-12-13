using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class SprzedazRepository : GenericRepository<Sprzedaz>, ISprzedazRepository
{
    public SprzedazRepository(AppDbContext context) : base(context) { }

    public async Task<Sprzedaz?> GetZPozycjamiAsync(int id) =>
        await Set.Include(s => s.Klient)
            .Include(s => s.Pozycje).ThenInclude(p => p.Towar)
            .Include(s => s.Faktura)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<List<Sprzedaz>> GetWOkresieAsync(DateOnly od, DateOnly dol)
    {
        var odTs = od.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var doTs = dol.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        return await Set.Include(s => s.Pozycje).ThenInclude(p => p.Towar)
            .Include(s => s.Klient)
            .Where(s => s.DataSprzedazy >= odTs && s.DataSprzedazy <= doTs)
            .ToListAsync();
    }

    public async Task<string> NastepnyNumerFakturyAsync()
    {
        var rok = DateTime.UtcNow.Year;
        var liczbaWRoku = await Context.Faktury.CountAsync(f => f.DataWystawienia.Year == rok);
        return $"FV/{rok}/{(liczbaWRoku + 1):D6}";
    }
}