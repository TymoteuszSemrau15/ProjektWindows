using System.Threading.Tasks;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/sprzedaze")]
[Authorize(Policy = "Magazynier")]
public class SprzedazeController : ControllerBase
{
    private readonly ISprzedazService _service;
    public SprzedazeController(ISprzedazService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<SprzedazWidok>> Utworz(UtworzSprzedazRequest request) =>
        Ok(await _service.ZrealizujSprzedazAsync(request));
}