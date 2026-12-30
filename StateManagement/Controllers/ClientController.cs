
using Microsoft.AspNetCore.Mvc;

namespace StateManagementDemo.Controllers;

public class ClientController : Controller
{
    // Main Page
    public IActionResult Index()
    {
        ViewBag.CookieValue =
            Request.Cookies["Username"];

        return View();
    }

    // COOKIE MANAGEMENT

    [HttpPost]
    public IActionResult SaveCookie(string username)
    {
        Response.Cookies.Append(
            "Username",
            username,
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax
            });

        return RedirectToAction("Index");
    }

    public IActionResult RemoveCookie()
    {
        Response.Cookies.Delete("Username");

        return RedirectToAction("Index");
    }

    // QUERY STRING

    public IActionResult Query(string username)
    {
        ViewBag.Username = username;

        return View();
    }

    // HIDDEN FIELD

    public IActionResult Hidden()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Hidden(int studentId)
    {
        ViewBag.StudentId = studentId;

        return View("HiddenResult");
    }
}
