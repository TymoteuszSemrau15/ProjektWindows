using System.Collections.Generic;
using MagazynProjekt.Models.Dto;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MagazynProjekt.Controllers.Api;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var wynik = await _authService.ZalogujAsync(request);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, wynik.PracownikId.ToString()),
            new(ClaimTypes.Name, wynik.ImieNazwisko),
            new("rola", wynik.Rola)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Ok(wynik);
    }

    [HttpGet("ja")]
    [Authorize]
    public IActionResult Ja()
    {
        return Ok(new
        {
            pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
            imieNazwisko = User.Identity?.Name,
            rola = User.FindFirstValue("rola")
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpPost("zmiana-hasla")]
    [Authorize]
    public async Task<IActionResult> ZmienHaslo(ZmianaHaslaRequest request)
    {
        var pracownikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _authService.ZmienHasloAsync(pracownikId, request);
        return NoContent();
    }
}