using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

public class KontoController : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Logowanie()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpGet]
    [Authorize]
    public IActionResult ZmianaHasla() => View();
}