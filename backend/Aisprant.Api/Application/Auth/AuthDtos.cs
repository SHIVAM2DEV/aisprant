namespace Aisprant.Api.Application.Auth;

public sealed record RegisterRequest(string UserId, string Password, string DisplayName);
public sealed record LoginRequest(string UserId, string Password, string? DeviceName = null);
public sealed record ForgotPasswordRequest(string UserId, string DisplayName, string NewPassword);
public sealed record RefreshTokenRequest(string RefreshToken, string? DeviceName = null);
public sealed record LogoutRequest(string RefreshToken);
public sealed record AuthResponse(
    Guid Id,
    string UserId,
    string DisplayName,
    string Role,
    string Token,
    DateTimeOffset ExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);
public sealed record SessionDto(Guid Id, string DeviceName, string IpAddress, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt);
