using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MagazynProjekt.Repositories.Implementations;

public class PracownikRepository : GenericRepository<Pracownik>, IPracownikRepository
{
    public PracownikRepository(AppDbContext context) : base(context) { }

    public async Task<Pracownik?> GetByLoginAsync(string login) =>
        await Set.FirstOrDefaultAsync(p => p.Login == login);
}