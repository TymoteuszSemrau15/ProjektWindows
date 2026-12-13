using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IDostawaRepository : IGenericRepository<Dostawa>
{
    Task<Dostawa?> GetZPozycjamiAsync(int id);
    Task<List<Dostawa>> GetWszystkieAsync();
    Task<List<Dostawa>> GetZatwierdzoneWOkresieAsync(DateOnly od, DateOnly dol);
}