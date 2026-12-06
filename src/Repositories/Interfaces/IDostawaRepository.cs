using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IDostawaRepository : IGenericRepository<Dostawa>
{
    Task<Dostawa?> GetZPozycjamiAsync(int id);
    Task<List<Dostawa>> GetZatwierdzoneWOkresieAsync(DateOnly od, DateOnly dol);
}