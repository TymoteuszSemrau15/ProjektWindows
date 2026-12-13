using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

[Authorize]
public class BlokadyController : Controller
{
    public IActionResult Index() => View();
}