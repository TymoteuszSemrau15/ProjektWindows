using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IRaportService
{
    Task<List<WierszRaportuSprzedazy>> RaportSprzedazyAsync(RaportSprzedazyRequest request);
    Task<List<WierszRaportuDostaw>> RaportDostawAsync(RaportDostawRequest request);
}