﻿using System.Collections.Generic;
using System.Linq;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Repositories.Interfaces;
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
    private readonly IGenericRepository<Producent> _producenci;
    private readonly IGenericRepository<RodzajTowaru> _rodzaje;

    public TowaryController(ITowarService service, IGenericRepository<Producent> producenci,
        IGenericRepository<RodzajTowaru> rodzaje)
    {
        _service = service;
        _producenci = producenci;
        _rodzaje = rodzaje;
    }

    
    [HttpGet("wyszukaj")]
    public async Task<ActionResult<List<TowarWyszukanyWidok>>> Wyszukaj(
        [FromQuery] string? fraza, [FromQuery] string sortujPo = "nazwa", [FromQuery] bool malejaco = false)
    {
        var wynik = await _service.WyszukajAsync(new KryteriaWyszukiwaniaTowaru(fraza, sortujPo, malejaco));
        if (wynik.Count == 0) return Ok(new { komunikat = "Nie znaleziono towarów.", wyniki = wynik });
        return Ok(wynik);
    }

    
    [HttpGet("ewidencja/ilosciowa")]
    public async Task<ActionResult<List<EwidencjaIlosciowaWidok>>> EwidencjaIlosciowa() =>
        Ok(await _service.GetEwidencjeIlosciowaAsync());

    [HttpGet("ewidencja/wartosciowa")]
    public async Task<ActionResult<List<EwidencjaWartosciowaWidok>>> EwidencjaWartosciowa() =>
        Ok(await _service.GetEwidencjeWartosciowaAsync());


    [HttpPost]
    public async Task<ActionResult<UtworzonyTowarWidok>> Utworz(UtworzTowarRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var wynik = await _service.UtworzAsync(request, pracownikId);
        return Ok(wynik);
    }

   
    [HttpPut("{id:int}/atrybuty")]
    [Authorize(Policy = "Kierownik")]
    public async Task<IActionResult> UstawAtrybuty(int id, UstawAtrybutyTowaruRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _service.UstawAtrybutyAsync(id, request, pracownikId);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Kierownik")]
    public async Task<IActionResult> Usun(int id)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _service.DeaktywujAsync(id, pracownikId);
        return NoContent();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TowarSzczegolyWidok>> Szczegoly(int id) =>
        Ok(await _service.GetSzczegolyAsync(id));

    
    [HttpGet("producenci")]
    public async Task<ActionResult<List<ProducentWidok>>> Producenci()
    {
        var lista = await _producenci.GetAllAsync();
        return Ok(lista.Select(p => new ProducentWidok(p.Id, p.Nazwa, p.Nip))
            .OrderBy(p => p.Nazwa).ToList());
    }

    [HttpPost("producenci")]
    public async Task<ActionResult<ProducentWidok>> NowyProducent(NowyProducentRequest request)
    {
        var producent = new Producent { Nazwa = request.Nazwa.Trim(), Nip = request.Nip.Trim(), Siedziba = request.Siedziba };
        await _producenci.AddAsync(producent);
        await _producenci.SaveChangesAsync();
        return Ok(new ProducentWidok(producent.Id, producent.Nazwa, producent.Nip));
    }

   
    [HttpGet("rodzaje")]
    public async Task<ActionResult<List<RodzajWidok>>> Rodzaje()
    {
        var lista = await _rodzaje.GetAllAsync();
        return Ok(lista.Select(r => new RodzajWidok(r.Id, r.Nazwa)).OrderBy(r => r.Nazwa).ToList());
    }

    [HttpPost("rodzaje")]
    public async Task<ActionResult<RodzajWidok>> NowyRodzaj(NowyRodzajRequest request)
    {
        var rodzaj = new RodzajTowaru { Nazwa = request.Nazwa.Trim() };
        await _rodzaje.AddAsync(rodzaj);
        await _rodzaje.SaveChangesAsync();
        return Ok(new RodzajWidok(rodzaj.Id, rodzaj.Nazwa));
    }
}