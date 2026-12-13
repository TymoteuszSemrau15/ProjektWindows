using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

[Authorize]
public class RaportyController : Controller
{
    public IActionResult Index() => View();
}