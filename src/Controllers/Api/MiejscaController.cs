using System.Collections.Generic;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/miejsca")]
[Authorize(Policy = "Magazynier")]
public class MiejscaController : ControllerBase
{
    private readonly IMiejsceMagazynoweService _service;
    public MiejscaController(IMiejsceMagazynoweService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<MiejsceWidok>>> Lista() => Ok(await _service.ListujAsync());

    [HttpPost]
    public async Task<ActionResult<int>> Utworz(UtworzMiejsceRequest request) =>
        Ok(new { id = await _service.UtworzAsync(request) });

    [HttpGet("magazyny")]
    public async Task<ActionResult<List<MagazynWidok>>> Magazyny() => Ok(await _service.ListujMagazynyAsync());

    [HttpPost("magazyny")]
    public async Task<ActionResult<MagazynWidok>> NowyMagazyn(NowyMagazynRequest request) =>
        Ok(await _service.NowyMagazynAsync(request));
}