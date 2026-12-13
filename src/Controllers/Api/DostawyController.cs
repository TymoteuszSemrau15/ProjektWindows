using System.Collections.Generic;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/dostawy")]
[Authorize(Policy = "Magazynier")]
public class DostawyController : ControllerBase
{
    private readonly IDostawaService _service;
    public DostawyController(IDostawaService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<DostawaListaWidok>>> Lista() => Ok(await _service.ListujAsync());

    [HttpPost]
    public async Task<ActionResult<int>> Utworz(UtworzDostaweRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var id = await _service.UtworzDostaweAsync(request, pracownikId);
        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DostawaWidok>> Get(int id) => Ok(await _service.GetAsync(id));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Edytuj(int id, EdytujDostaweRequest request)
    {
        await _service.EdytujAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Usun(int id)
    {
        await _service.UsunAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/pozycje")]
    public async Task<ActionResult<int>> DodajPozycje(int id, DodajPozycjeDostawyRequest request) =>
        Ok(await _service.DodajPozycjeAsync(id, request));

    [HttpDelete("{id:int}/pozycje/{pozycjaId:int}")]
    public async Task<IActionResult> UsunPozycje(int id, int pozycjaId)
    {
        await _service.UsunPozycjeAsync(id, pozycjaId);
        return NoContent();
    }

    [HttpPost("{id:int}/przydzial-miejsc")]
    public async Task<IActionResult> PrzydzielMiejsca(int id, PrzydzielMiejsceRequest request)
    {
        await _service.PrzydzielMiejscaAsync(id, request);
        return NoContent();
    }

    [HttpPost("{id:int}/pozycje/{pozycjaId:int}/auto-przydzial")]
    public async Task<IActionResult> AutoPrzydziel(int id, int pozycjaId)
    {
        await _service.AutoPrzydzielMiejscaAsync(id, pozycjaId);
        return NoContent();
    }

    [HttpPost("{id:int}/zatwierdz")]
    public async Task<ActionResult<DostawaWidok>> Zatwierdz(int id, ZatwierdzDostaweRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _service.ZatwierdzAsync(id, request, pracownikId));
    }

    // Kartoteka dostawców
    [HttpGet("dostawcy")]
    public async Task<ActionResult<List<DostawcaWidok>>> Dostawcy() => Ok(await _service.GetDostawcyAsync());

    [HttpPost("dostawcy")]
    public async Task<ActionResult<DostawcaWidok>> NowyDostawca(NowyDostawcaRequest request) =>
        Ok(await _service.NowyDostawcaAsync(request));

    // Wolne miejsca magazynowe – do przydziału partii
    [HttpGet("miejsca")]
    public async Task<ActionResult<List<MiejsceWidok>>> Miejsca() => Ok(await _service.GetWolneMiejscaAsync());
}