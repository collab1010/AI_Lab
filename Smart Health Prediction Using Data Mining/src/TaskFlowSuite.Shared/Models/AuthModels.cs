using System.ComponentModel.DataAnnotations;

namespace TaskFlowSuite.Shared.Models;

public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = "demo@taskflow.dev";
    [Required, MinLength(6)]
    public string Password { get; set; } = "Demo123!";
}

public class RegisterRequest
{
    [Required, StringLength(60, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
}
