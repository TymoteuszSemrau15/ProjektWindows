using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class BlokadaRepository : GenericRepository<Blokada>, IBlokadaRepository
{
    public BlokadaRepository(AppDbContext context) : base(context) { }

    public async Task<Blokada?> GetAktywnaDlaTowaruAsync(int towarId) =>
        await Set.Where(b => b.TowarId == towarId && b.DataZdjecia == null)
            .OrderByDescending(b => b.DataZalozenia)
            .FirstOrDefaultAsync();

    public async Task<List<Blokada>> GetHistoriaDlaTowaruAsync(int towarId) =>
        await Set.Where(b => b.TowarId == towarId)
            .OrderByDescending(b => b.DataZalozenia)
            .ToListAsync();
}