using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AuthorizationDemo.Data;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=authorization.db"));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Configure authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy("ITDepartment",
        policy => policy.RequireClaim("Department", "IT"));
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Authorization}/{action=Index}/{id?}");

// Create database roles and demo users
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Faculty", "Student" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role));
        }
    }

    await CreateUser(userManager, "admin@test.com",
        "Admin@123", "Admin", "IT");

    await CreateUser(userManager, "faculty@test.com",
        "Faculty@123", "Faculty", "IT");

    await CreateUser(userManager, "student@test.com",
        "Student@123", "Student", "Science");
}

app.Run();

// Helper method to create demo users
static async Task CreateUser(
    UserManager<IdentityUser> manager,
    string email,
    string password,
    string role,
    string department)
{
    var user = await manager.FindByEmailAsync(email);

    if (user == null)
    {
        user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await manager.CreateAsync(user, password);

        if (!result.Succeeded)
            throw new Exception(string.Join(", ",
                result.Errors.Select(e => e.Description)));
    }

    if (!await manager.IsInRoleAsync(user, role))
        await manager.AddToRoleAsync(user, role);

    var claims = await manager.GetClaimsAsync(user);

    if (!claims.Any(c => c.Type == "Department"))
    {
        await manager.AddClaimAsync(user,
            new Claim("Department", department));
    }
}