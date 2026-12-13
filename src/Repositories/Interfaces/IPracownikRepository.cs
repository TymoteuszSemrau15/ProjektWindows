using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IPracownikRepository : IGenericRepository<Pracownik>
{
    Task<Pracownik?> GetByLoginAsync(string login);
}