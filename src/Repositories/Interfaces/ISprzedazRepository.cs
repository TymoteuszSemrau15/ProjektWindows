using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface ISprzedazRepository : IGenericRepository<Sprzedaz>
{
    Task<Sprzedaz?> GetZPozycjamiAsync(int id);
    Task<List<Sprzedaz>> GetWOkresieAsync(DateOnly od, DateOnly dol);
    Task<string> NastepnyNumerFakturyAsync();
}