
using Microsoft.AspNetCore.Mvc;
using JQueryApiDemo.Models;

namespace JQueryApiDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<UserResponse> users = new();

    private static int nextId = 1;

    // GET: api/users
    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(users);
    }

    // GET: api/users/1
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);

        if (user == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public IActionResult CreateUser(
        [FromBody] CreateUserRequest request)
    {
        var existingUser = users.FirstOrDefault(
            u => u.Email.Equals(
                request.Email,
                StringComparison.OrdinalIgnoreCase));

        if (existingUser != null)
        {
            return Conflict(new
            {
                message = "Email already exists."
            });
        }

        var user = new UserResponse
        {
            Id = nextId++,
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone
        };

        users.Add(user);

        return CreatedAtAction(
            nameof(GetUser),
            new { id = user.Id },
            user);
    }
}
