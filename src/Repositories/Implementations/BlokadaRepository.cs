using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class BlokadaRepository : GenericRepository<Blokada>, IBlokadaRepository
{
    public BlokadaRepository(AppDbContext context) : base(context) { }

    public async Task<Blokada?> GetAktywnaDlaTowaruAsync(int towarId)
    {
        var dzisiaj = DateOnly.FromDateTime(DateTime.UtcNow);

        return await Set
            .Where(b => b.TowarId == towarId
                        && b.DataZdjecia == null
                        && b.DataOd <= dzisiaj
                        && b.DataDo >= dzisiaj)
            .OrderByDescending(b => b.DataZalozenia)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Blokada>> GetHistoriaDlaTowaruAsync(int towarId) =>
        await Set.Where(b => b.TowarId == towarId)
            .OrderByDescending(b => b.DataZalozenia)
            .ToListAsync();
}