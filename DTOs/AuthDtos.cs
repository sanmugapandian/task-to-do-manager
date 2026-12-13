using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

internal static class PasswordRules
{
    public const string Regex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$";
    public const string ErrorMessage = "Use upper and lower case letters and at least one number.";
}

public sealed class RegisterRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(10), StringLength(128)]
    [RegularExpression(PasswordRules.Regex, ErrorMessage = PasswordRules.ErrorMessage)]
    public string Password { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed class AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
    public UserResponse User { get; init; } = new();
}

public sealed class UserResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}

public sealed class ForgotPasswordRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;
}

public sealed class ResetPasswordRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Token { get; init; } = string.Empty;

    [Required, MinLength(10), StringLength(128)]
    [RegularExpression(PasswordRules.Regex, ErrorMessage = PasswordRules.ErrorMessage)]
    public string NewPassword { get; init; } = string.Empty;
}

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required, MinLength(10), StringLength(128)]
    [RegularExpression(PasswordRules.Regex, ErrorMessage = PasswordRules.ErrorMessage)]
    public string NewPassword { get; init; } = string.Empty;
}