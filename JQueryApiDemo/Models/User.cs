
using System.ComponentModel.DataAnnotations;

namespace JQueryApiDemo.Models;

public class CreateUserRequest
{
    [Required]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";

    [Required]
    [RegularExpression(@"^\d{10}$")]
    public string Phone { get; set; } = "";
}

public class UserResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Email { get; set; } = "";

    public string Phone { get; set; } = "";
}
