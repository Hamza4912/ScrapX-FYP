using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScrapX.Common;
using ScrapX.Data;
using ScrapX.Data.Entities;
using ScrapX.DTOs;
using ScrapX.Helpers;

namespace ScrapX.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserDto> GetCurrentUserAsync(int userId);
}

public class AuthService(
    ScrapXContext db,
    IPasswordHasher<AppUser> hasher,
    ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (!Roles.SelfRegistration.Contains(request.Role))
            throw AppException.BadRequest(
                $"Invalid role. Allowed values: {string.Join(", ", Roles.SelfRegistration)}.");

        if (!PhoneHelper.TryNormalize(request.Phone, out var phone))
            throw AppException.BadRequest("Invalid phone number. Expected format: 03XXXXXXXXX.");

        if (await db.AppUsers.AnyAsync(u => u.Phone == phone))
            throw AppException.Conflict("An account with this phone number already exists.");

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        if (email != null && await db.AppUsers.AnyAsync(u => u.Email == email))
            throw AppException.Conflict("An account with this email address already exists.");

        var user = new AppUser
        {
            UserRole = request.Role,
            FullName = request.FullName.Trim(),
            Phone = phone,
            Email = email,
            PasswordHash = "",
            IsPhoneVerified = false,
            Status = "Active",
            Language = request.Language
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.AppUsers.Add(user);
        await db.SaveChangesAsync();

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        const string invalidCredentials = "Invalid phone number or password.";

        if (!PhoneHelper.TryNormalize(request.Phone, out var phone))
            throw AppException.Unauthorized(invalidCredentials);

        var user = await db.AppUsers.FirstOrDefaultAsync(u => u.Phone == phone)
                   ?? throw AppException.Unauthorized(invalidCredentials);

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw AppException.Unauthorized(invalidCredentials);

        if (user.Status != "Active")
            throw AppException.Forbidden("This account is not active. Please contact support.");

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            await db.SaveChangesAsync();
        }

        return BuildResponse(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(int userId)
    {
        var user = await db.AppUsers.FindAsync(userId)
                   ?? throw AppException.NotFound("User not found.");
        return ToDto(user);
    }

    private AuthResponse BuildResponse(AppUser user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResponse { Token = token, ExpiresAt = expiresAt, User = ToDto(user) };
    }

    private static UserDto ToDto(AppUser user) => new()
    {
        UserId = user.UserId,
        FullName = user.FullName,
        Phone = user.Phone,
        Email = user.Email,
        Role = user.UserRole,
        Language = user.Language
    };
}