using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IBlokadaService
{
    Task<BlokadaWidok> ZalozAsync(ZalozBlokadeRequest request);
    Task<BlokadaWidok> ZdejmijAsync(int towarId, ZdejmijBlokadeRequest request);
    Task<List<BlokadaWidok>> GetHistoriaAsync(int towarId);
}