using System.Threading.Tasks;
using MagazynProjekt.Models.Entities;

namespace MagazynProjekt.Repositories.Interfaces;

public interface IDziennikOperacjiRepository
{
    Task ZapiszAsync(int? pracownikId, string operacja, string? encja = null, long? encjaId = null, string? opis = null);
}