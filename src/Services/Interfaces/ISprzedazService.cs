using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface ISprzedazService
{
    Task<SprzedazWidok> ZrealizujSprzedazAsync(UtworzSprzedazRequest request);
}