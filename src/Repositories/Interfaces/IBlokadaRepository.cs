using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IBlokadaRepository : IGenericRepository<Blokada>
{
    Task<Blokada?> GetAktywnaDlaTowaruAsync(int towarId);
    Task<List<Blokada>> GetHistoriaDlaTowaruAsync(int towarId);
}