using System.Collections.Generic;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/towary")]
[Authorize(Policy = "Magazynier")]
public class TowaryController : ControllerBase
{
    private readonly ITowarService _service;
    public TowaryController(ITowarService service) => _service = service;

    // UC06
    [HttpGet("wyszukaj")]
    public async Task<ActionResult<List<TowarWyszukanyWidok>>> Wyszukaj(
        [FromQuery] string? fraza, [FromQuery] string sortujPo = "nazwa", [FromQuery] bool malejaco = false)
    {
        var wynik = await _service.WyszukajAsync(new KryteriaWyszukiwaniaTowaru(fraza, sortujPo, malejaco));
        if (wynik.Count == 0) return Ok(new { komunikat = "Nie znaleziono towarów.", wyniki = wynik });
        return Ok(wynik);
    }

    // UC03
    [HttpGet("ewidencja/ilosciowa")]
    public async Task<ActionResult<List<EwidencjaIlosciowaWidok>>> EwidencjaIlosciowa() =>
        Ok(await _service.GetEwidencjeIlosciowaAsync());

    [HttpGet("ewidencja/wartosciowa")]
    public async Task<ActionResult<List<EwidencjaWartosciowaWidok>>> EwidencjaWartosciowa() =>
        Ok(await _service.GetEwidencjeWartosciowaAsync());

    // UC04 – tylko Kierownik
    [HttpPut("{id:int}/atrybuty")]
    [Authorize(Policy = "Kierownik")]
    public async Task<IActionResult> UstawAtrybuty(int id, UstawAtrybutyTowaruRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _service.UstawAtrybutyAsync(id, request, pracownikId);
        return NoContent();
    }
}