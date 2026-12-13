using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IMiejsceMagazynoweService
{
    Task<int> UtworzAsync(UtworzMiejsceRequest request);
    Task<List<MiejsceWidok>> ListujAsync();
    Task<List<MagazynWidok>> ListujMagazynyAsync();
    Task<MagazynWidok> NowyMagazynAsync(NowyMagazynRequest request);
}