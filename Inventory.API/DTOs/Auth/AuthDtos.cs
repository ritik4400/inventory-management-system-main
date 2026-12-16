using System.ComponentModel.DataAnnotations;

namespace Inventory.API.DTOs.Auth;

public sealed class SignupRequest
{
    [Required, MinLength(2), MaxLength(200), RegularExpression(@".*\S.*")] public string CompanyName { get; set; } = string.Empty;
    [Required, MinLength(3), MaxLength(50), RegularExpression(@".*\S.*")] public string Username { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8), MaxLength(100)] public string Password { get; set; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, RegularExpression(@".*\S.*")] public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(string Token);