using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Application.Services;

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAt) Create(AppUser user);
}
