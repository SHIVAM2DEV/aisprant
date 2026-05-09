using Aisprant.Api.Application.Common;
using Aisprant.Api.Application.Services;
using Aisprant.Api.Domain.Entities;
using Aisprant.Api.Infrastructure.Data;
using Aisprant.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Aisprant.Api.Application.Auth;

public sealed class AuthService(
    IUserRepository users,
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        ValidateRegister(request);
        var normalizedUserId = request.UserId.Trim().ToLowerInvariant();

        if (await users.ExistsAsync(normalizedUserId, cancellationToken))
        {
            throw new AppException("UserID is already registered.", StatusCodes.Status409Conflict);
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserId = normalizedUserId,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = normalizedUserId is "admin" ? UserRole.Admin : UserRole.Student,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        await users.AddAsync(user, cancellationToken);
        return await IssueAsync(user, "Registration", string.Empty, cancellationToken);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, string ipAddress, CancellationToken cancellationToken)
    {
        var normalizedUserId = request.UserId.Trim().ToLowerInvariant();
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.UserId == normalizedUserId, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AppException("Invalid UserID or password.", StatusCodes.Status401Unauthorized);
        }

        user.LastSeenAt = DateTimeOffset.UtcNow;
        user.UpdatedAt = DateTimeOffset.UtcNow;
        return await IssueAsync(user, request.DeviceName ?? "Web", ipAddress, cancellationToken);
    }

    public async Task ResetPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        ValidateResetPassword(request);
        var normalizedUserId = request.UserId.Trim().ToLowerInvariant();
        var displayName = request.DisplayName.Trim();
        var user = await dbContext.Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.UserId == normalizedUserId, cancellationToken);

        if (user is null || !user.IsActive || !string.Equals(user.DisplayName, displayName, StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("We could not verify this account.", StatusCodes.Status400BadRequest);
        }

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.UpdatedAt = DateTimeOffset.UtcNow;

        foreach (var refreshToken in user.RefreshTokens.Where(x => x.RevokedAt is null))
        {
            refreshToken.RevokedAt = DateTimeOffset.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, string ipAddress, CancellationToken cancellationToken)
    {
        var hash = HashToken(request.RefreshToken);
        var session = await dbContext.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);

        if (session is null || session.RevokedAt is not null || session.ExpiresAt <= DateTimeOffset.UtcNow || !session.User.IsActive)
        {
            throw new AppException("Refresh session is invalid.", StatusCodes.Status401Unauthorized);
        }

        session.RevokedAt = DateTimeOffset.UtcNow;
        session.User.LastSeenAt = DateTimeOffset.UtcNow;
        session.User.UpdatedAt = DateTimeOffset.UtcNow;
        return await IssueAsync(session.User, request.DeviceName ?? session.DeviceName, ipAddress, cancellationToken);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken)
    {
        var hash = HashToken(request.RefreshToken);
        var session = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
        if (session is not null)
        {
            session.RevokedAt = DateTimeOffset.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IReadOnlyList<SessionDto>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.RevokedAt == null && x.ExpiresAt > DateTimeOffset.UtcNow)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new SessionDto(x.Id, x.DeviceName, x.IpAddress, x.CreatedAt, x.ExpiresAt))
            .ToListAsync(cancellationToken);
    }

    private async Task<AuthResponse> IssueAsync(
        AppUser user,
        string deviceName,
        string ipAddress,
        CancellationToken cancellationToken)
    {
        var token = jwtTokenService.Create(user);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshExpiresAt = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenDays);

        dbContext.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            DeviceName = deviceName.Trim()[..Math.Min(deviceName.Trim().Length, 180)],
            IpAddress = ipAddress,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = refreshExpiresAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return new AuthResponse(
            user.Id,
            user.UserId,
            user.DisplayName,
            user.Role.ToString(),
            token.Token,
            token.ExpiresAt,
            refreshToken,
            refreshExpiresAt);
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static void ValidateRegister(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) || request.UserId.Trim().Length < 4)
        {
            throw new AppException("UserID must be at least 4 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Trim().Length < 2)
        {
            throw new AppException("Display name must be at least 2 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            throw new AppException("Password must be at least 8 characters.");
        }
    }

    private static void ValidateResetPassword(ForgotPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId) || request.UserId.Trim().Length < 4)
        {
            throw new AppException("UserID must be at least 4 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Trim().Length < 2)
        {
            throw new AppException("Display name must be at least 2 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
        {
            throw new AppException("New password must be at least 8 characters.");
        }
    }
}
