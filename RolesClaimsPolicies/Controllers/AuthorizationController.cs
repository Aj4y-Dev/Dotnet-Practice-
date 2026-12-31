using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AuthorizationDemo.Controllers;

[Authorize]
public class AuthorizationController : Controller
{
    public IActionResult Index()
    {
        return Content("Welcome to Authorization Demo!");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        return Content("Welcome Admin!");
    }

    [Authorize(Roles = "Faculty")]
    public IActionResult Faculty()
    {
        return Content("Welcome Faculty!");
    }

    [Authorize(Roles = "Student")]
    public IActionResult Student()
    {
        return Content("Welcome Student!");
    }

    [Authorize(Policy = "ITDepartment")]
    public IActionResult IT()
    {
        return Content("Welcome to IT Department!");
    }

    [Authorize(Policy = "AdminOnly")]
    public IActionResult Dashboard()
    {
        return Content("Admin Dashboard!");
    }
}