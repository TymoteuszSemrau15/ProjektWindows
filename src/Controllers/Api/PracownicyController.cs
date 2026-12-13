using System.Collections.Generic;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/pracownicy")]
[Authorize(Policy = "Kierownik")] // UC07: wyłącznie Kierownik Magazynu
public class PracownicyController : ControllerBase
{
    private readonly IPracownikService _service;
    public PracownicyController(IPracownikService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<PracownikWidok>>> GetAll() => Ok(await _service.GetWszystkichAsync());

    [HttpPost]
    public async Task<ActionResult<PracownikWidok>> Utworz(UtworzPracownikaRequest request)
    {
        var kierownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var wynik = await _service.UtworzPracownikaAsync(request, kierownikId);
        return CreatedAtAction(nameof(GetAll), new { id = wynik.Id }, wynik);
    }
}