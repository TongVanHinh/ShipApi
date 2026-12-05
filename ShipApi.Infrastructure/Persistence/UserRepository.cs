using Microsoft.EntityFrameworkCore;
using ShipApi.Application.Auth;
using ShipApi.Domain.Entities;

namespace ShipApi.Infrastructure.Persistence
{
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        public Task<User?> FindByZaloIdAsync(string zaloId, CancellationToken ct) =>
            db.Users.FirstOrDefaultAsync(u => u.ZaloId == zaloId, ct);
        public void Add(User user) => db.Users.Add(user);
        public Task SaveAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    }
}
