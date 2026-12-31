using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AuthorizationDemo.Models;

namespace AuthorizationDemo.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<IdentityUser> signInManager;

    public AccountController(
        SignInManager<IdentityUser> signInManager)
    {
        this.signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            false,
            false);

        if (result.Succeeded)
{
    var user = await signInManager.UserManager
        .FindByEmailAsync(model.Email);

    if (await signInManager.UserManager.IsInRoleAsync(user!, "Admin"))
        return RedirectToAction("Admin", "Authorization");

    if (await signInManager.UserManager.IsInRoleAsync(user!, "Faculty"))
        return RedirectToAction("Faculty", "Authorization");

    return RedirectToAction("Student", "Authorization");
}

        ModelState.AddModelError("", "Invalid email or password");

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();

        return RedirectToAction("Login");
    }

    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
public IActionResult AccessDenied()
{
    return Content("Access Denied! You don't have permission.");
}
}