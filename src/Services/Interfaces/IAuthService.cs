using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> ZalogujAsync(LoginRequest request);
    Task ZmienHasloAsync(int pracownikId, ZmianaHaslaRequest request);
}