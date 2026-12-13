using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface ITowarService
{
    Task UstawAtrybutyAsync(int towarId, UstawAtrybutyTowaruRequest request, int pracownikId);
    Task<List<TowarWyszukanyWidok>> WyszukajAsync(KryteriaWyszukiwaniaTowaru kryteria);
    Task<List<EwidencjaIlosciowaWidok>> GetEwidencjeIlosciowaAsync();
    Task<List<EwidencjaWartosciowaWidok>> GetEwidencjeWartosciowaAsync();
    Task<int> UtworzAsync(UtworzTowarRequest request, int pracownikId);
    Task<TowarSzczegolyWidok> GetSzczegolyAsync(int towarId);
}