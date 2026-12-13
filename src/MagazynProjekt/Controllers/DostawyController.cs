using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MagazynProjekt.Controllers;

[Authorize]
public class DostawyController : Controller
{
    public IActionResult Index() => View();
}