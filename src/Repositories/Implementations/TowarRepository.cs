using System.Linq;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class TowarRepository : GenericRepository<Towar>, ITowarRepository
{
    public TowarRepository(AppDbContext context) : base(context) { }

    public IQueryable<Towar> QueryZPowiazaniami() =>
        Set.Include(t => t.Producent)
            .Include(t => t.Rodzaj)
            .Include(t => t.Partie).ThenInclude(p => p.Stany).ThenInclude(s => s.Miejsce)
            .Include(t => t.Blokady);
}