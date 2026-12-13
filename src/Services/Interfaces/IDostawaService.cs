using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IDostawaService
{
    Task<int> UtworzDostaweAsync(UtworzDostaweRequest request, int pracownikId);
    Task<int> DodajPozycjeAsync(int dostawaId, DodajPozycjeDostawyRequest request);
    Task PrzydzielMiejscaAsync(int dostawaId, PrzydzielMiejsceRequest request);
    Task<DostawaWidok> ZatwierdzAsync(int dostawaId, ZatwierdzDostaweRequest request, int pracownikId);
    Task<DostawaWidok> GetAsync(int dostawaId);
    Task<List<DostawaListaWidok>> ListujAsync();
    Task<List<DostawcaWidok>> GetDostawcyAsync();
    Task<DostawcaWidok> NowyDostawcaAsync(NowyDostawcaRequest request);
    Task<List<MiejsceWolneWidok>> GetWolneMiejscaAsync();
}