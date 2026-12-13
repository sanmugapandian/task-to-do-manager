using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.DTOs;

public sealed class CategoryWriteRequest
{
    [Required, StringLength(60, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;
}

public sealed class CategoryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int TaskCount { get; init; }
}

public sealed class ProfileUpdateRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;
}