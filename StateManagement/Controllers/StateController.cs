
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace StateManagementDemo.Controllers;

public class StateController : Controller
{
    private readonly IMemoryCache _cache;

    public StateController(IMemoryCache cache)
    {
        _cache = cache;
    }

    // Main Page
    public IActionResult Index()
    {
        ViewBag.Username =
            HttpContext.Session.GetString("Username");

        ViewBag.Message =
            TempData["Message"];

        ViewBag.CookieValue =
            Request.Cookies["Username"];

        return View();
    }

    // SESSION MANAGEMENT

    [HttpPost]
    public IActionResult SaveSession(string username)
    {
        HttpContext.Session.SetString("Username", username);

        return RedirectToAction("Index");
    }

    public IActionResult RemoveSession()
    {
        HttpContext.Session.Remove("Username");

        return RedirectToAction("Index");
    }

    // TEMPDATA MANAGEMENT

    public IActionResult SaveTempData()
    {
        TempData["Message"] =
            "Data transferred successfully using TempData!";

        return RedirectToAction("TempResult");
    }

    public IActionResult TempResult()
    {
        return View();
    }

    // HTTPCONTEXT

    public IActionResult HttpInfo()
    {
        ViewBag.Method = HttpContext.Request.Method;
        ViewBag.Path = HttpContext.Request.Path;
        ViewBag.UserAgent =
            HttpContext.Request.Headers["User-Agent"].ToString();

        HttpContext.Response.Headers["App-Name"] =
            "StateManagementDemo";

        return View();
    }

    // CACHE MANAGEMENT

    public IActionResult CacheData()
    {
        string data = _cache.GetOrCreate(
            "ProductData", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5);

                return "Cached product information";
            })!;

        ViewBag.CacheData = data;

        return View();
    }

    public IActionResult RemoveCache()
    {
        _cache.Remove("ProductData");

        return RedirectToAction("Index");
    }
}
