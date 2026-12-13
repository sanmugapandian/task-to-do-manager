using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfileController(AppDbContext db, IPasswordHasher<User> passwordHasher) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<UserResponse>> GetProfile(CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(item => item.Id == UserId, cancellationToken);
        return user is null
            ? NotFound()
            : Ok(new UserResponse { Id = user.Id, Name = user.Name, Email = user.Email });
    }

    [HttpPut]
    public async Task<ActionResult<UserResponse>> UpdateProfile(ProfileUpdateRequest request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        if (name.Length < 2)
        {
            return BadRequest(new { message = "Name must be at least 2 characters." });
        }

        var user = await db.Users.SingleOrDefaultAsync(item => item.Id == UserId, cancellationToken);
        if (user is null) return NotFound();
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(item => item.Id != UserId && item.Email == email, cancellationToken))
        {
            return Conflict(new { message = "An account with this email already exists." });
        }

        user.Name = name;
        user.Email = email;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new UserResponse { Id = user.Id, Name = user.Name, Email = user.Email });
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await db.Users.SingleOrDefaultAsync(item => item.Id == UserId, cancellationToken);
        if (user is null) return NotFound();
        if (passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresAt = null;
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { message = "Your password has been updated." });
    }
}