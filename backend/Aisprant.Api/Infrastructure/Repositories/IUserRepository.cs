using Aisprant.Api.Domain.Entities;

namespace Aisprant.Api.Infrastructure.Repositories;

public interface IUserRepository
{
    Task<AppUser?> FindByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(string userId, CancellationToken cancellationToken);
    Task AddAsync(AppUser user, CancellationToken cancellationToken);
}
