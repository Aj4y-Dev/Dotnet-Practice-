using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecurityApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return Content("Welcome! You are logged in.");
    }
}