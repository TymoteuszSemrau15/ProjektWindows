using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class PartiaRepository : GenericRepository<Partia>, IPartiaRepository
{
    public PartiaRepository(AppDbContext context) : base(context) { }

    public async Task<List<Partia>> GetDostepnePartieFefoAsync(int towarId) =>
        await Set.Include(p => p.Stany).ThenInclude(s => s.Miejsce)
            .Where(p => p.TowarId == towarId && p.Stany.Any(s => s.Ilosc > 0))
            .OrderBy(p => p.DataWaznosci)
            .ToListAsync();
}