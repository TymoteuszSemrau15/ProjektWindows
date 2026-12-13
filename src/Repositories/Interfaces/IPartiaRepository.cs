using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IPartiaRepository : IGenericRepository<Partia>
{
    /// Partie towaru posortowane FEFO (First-Expired-First-Out) z dostępnym stanem > 0.
    Task<List<Partia>> GetDostepnePartieFefoAsync(int towarId);
}