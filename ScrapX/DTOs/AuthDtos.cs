using System.ComponentModel.DataAnnotations;

namespace ScrapX.DTOs;

public class RegisterRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = "";

    [Required]
    public string Phone { get; set; } = "";

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = "";

    [Required]
    public string Role { get; set; } = "Customer";   // Customer, Shop, Yard, LargeYard

    [RegularExpression("^(en|ur)$")]
    public string Language { get; set; } = "en";
}

public class LoginRequest
{
    [Required] public string Phone { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class UserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string Role { get; set; } = "";
    public string Language { get; set; } = "en";
}

public class AuthResponse
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}