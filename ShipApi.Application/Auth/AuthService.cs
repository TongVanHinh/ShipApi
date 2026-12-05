using ShipApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShipApi.Application.Auth
{
    public record ZaloProfile(string Id, string? Name, string? AvatarUrl);

    public interface IZaloClient
    {
        Task<ZaloProfile?> GetProfileAsync(string accessToken, CancellationToken ct);
    }

    public interface IUserRepository
    {
        Task<User?> FindByZaloIdAsync(string zaloId, CancellationToken ct);
        void Add(User user);
        Task SaveAsync(CancellationToken ct);
    }

    public class AuthService(IZaloClient zalo, IUserRepository users)
    {
        public async Task<User?> LoginWithZaloAsync(string accessToken, CancellationToken ct)
        {
            var profile = await zalo.GetProfileAsync(accessToken, ct);
            return profile is null ? null : await UpsertAsync(profile, ct);
        }

        public async Task<User> UpsertAsync(ZaloProfile p, CancellationToken ct)
        {
            var user = await users.FindByZaloIdAsync(p.Id, ct);
            if (user is null)
            {
                user = new User { ZaloId = p.Id, Name = "Người dùng Zalo" };
                users.Add(user);
            }
            if (!string.IsNullOrWhiteSpace(p.Name)) user.Name = p.Name;
            if (p.AvatarUrl is not null) user.AvatarUrl = p.AvatarUrl;
            await users.SaveAsync(ct);
            return user;
        }
    }
}
