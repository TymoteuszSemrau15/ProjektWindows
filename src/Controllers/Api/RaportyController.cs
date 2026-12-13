using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/raporty")]
[Authorize(Policy = "Kierownik")] // UC10 – wyłącznie Kierownik Magazynu
public class RaportyController : ControllerBase
{
    private readonly IRaportService _service;
    public RaportyController(IRaportService service) => _service = service;

    [HttpGet("sprzedaz")]
    public async Task<ActionResult<List<WierszRaportuSprzedazy>>> Sprzedaz(
        [FromQuery] DateOnly dataOd, [FromQuery] DateOnly dataDo, [FromQuery] string grupujPo = "produkty")
    {
        var wynik = await _service.RaportSprzedazyAsync(new RaportSprzedazyRequest(dataOd, dataDo, grupujPo));
        if (wynik.Count == 0) return Ok(new { komunikat = "Brak danych w wybranym okresie.", wiersze = wynik });
        return Ok(wynik);
    }

    [HttpGet("dostawy")]
    public async Task<ActionResult<List<WierszRaportuDostaw>>> Dostawy(
        [FromQuery] DateOnly dataOd, [FromQuery] DateOnly dataDo, [FromQuery] string grupujPo = "produkty")
    {
        var wynik = await _service.RaportDostawAsync(new RaportDostawRequest(dataOd, dataDo, grupujPo));
        if (wynik.Count == 0) return Ok(new { komunikat = "Brak danych w wybranym okresie.", wiersze = wynik });
        return Ok(wynik);
    }
}