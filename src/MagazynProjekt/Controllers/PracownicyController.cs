using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

[Authorize]
public class PracownicyController : Controller
{
    public IActionResult Index() => View();
}