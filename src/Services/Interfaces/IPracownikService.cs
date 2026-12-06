using MagazynProjekt.Models.Dto;

namespace MagazynProjekt.Services.Interfaces;

public interface IPracownikService
{
    Task<PracownikWidok> UtworzPracownikaAsync(UtworzPracownikaRequest request, int kierownikId);
    Task<List<PracownikWidok>> GetWszystkichAsync();
}