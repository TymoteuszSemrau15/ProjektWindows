using System.Linq;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface ITowarRepository : IGenericRepository<Towar>
{
    IQueryable<Towar> QueryZPowiazaniami();
}