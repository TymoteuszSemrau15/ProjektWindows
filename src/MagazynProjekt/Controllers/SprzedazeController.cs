using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

[Authorize]
public class SprzedazeController : Controller
{
    public IActionResult Index() => View();
}