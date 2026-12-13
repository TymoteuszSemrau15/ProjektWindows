using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IDostawaService
{
    Task<int> UtworzDostaweAsync(UtworzDostaweRequest request);
    Task<int> DodajPozycjeAsync(int dostawaId, DodajPozycjeDostawyRequest request);
    Task PrzydzielMiejscaAsync(int dostawaId, PrzydzielMiejsceRequest request);
    Task<DostawaWidok> ZatwierdzAsync(int dostawaId, ZatwierdzDostaweRequest request, int pracownikId);
    Task<DostawaWidok> GetAsync(int dostawaId);
}