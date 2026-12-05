using ShipApi.Application.Auth;
using ShipApi.Auth;
using ShipApi.Domain.Entities;

namespace ShipApi.Endpoints
{
    public record ZaloLoginRequest(string? AccessToken);
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app, bool allowDevLogin)
        {
            var group = app.MapGroup("/api/auth");

            group.MapPost("/zalo", async (ZaloLoginRequest r, AuthService auth,
                JwtTokenService tokens, CancellationToken ct) =>
            {
                if (string.IsNullOrWhiteSpace(r.AccessToken)) return Results.BadRequest();
                var user = await auth.LoginWithZaloAsync(r.AccessToken, ct);
                return user is null ? Results.Unauthorized() : Success(user, tokens);
            });

            if (allowDevLogin)
                group.MapPost("/dev", async (AuthService auth, JwtTokenService tokens, CancellationToken ct) =>
                    Success(await auth.UpsertAsync(new ZaloProfile("dev-user", "Khách dùng thử", null), ct), tokens));
        }

        private static IResult Success(User u, JwtTokenService tokens) =>
            Results.Ok(new { token = tokens.Create(u), user = new { u.Id, u.Name, u.AvatarUrl } });
    }
}
