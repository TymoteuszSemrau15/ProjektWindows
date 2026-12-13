using System.Collections.Generic;
using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/towary/{towarId:int}/blokady")]
[Authorize(Policy = "Kierownik")] // UC08/UC09 – wyłącznie Kierownik Magazynu
public class BlokadyController : ControllerBase
{
    private readonly IBlokadaService _service;
    public BlokadyController(IBlokadaService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<BlokadaWidok>>> Historia(int towarId) =>
        Ok(await _service.GetHistoriaAsync(towarId));

    [HttpPost]
    public async Task<ActionResult<BlokadaWidok>> Zaloz(int towarId, ZalozBlokadeRequest request)
    {
        if (request.TowarId != towarId) return BadRequest("TowarId w ścieżce i treści żądania muszą się zgadzać.");
        return Ok(await _service.ZalozAsync(request));
    }

    [HttpPost("zdejmij")]
    public async Task<ActionResult<BlokadaWidok>> Zdejmij(int towarId, ZdejmijBlokadeRequest request) =>
        Ok(await _service.ZdejmijAsync(towarId, request));
}