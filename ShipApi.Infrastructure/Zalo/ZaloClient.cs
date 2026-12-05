using Microsoft.Extensions.Logging;
using ShipApi.Application.Auth;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ShipApi.Infrastructure.Zalo
{
    public record ZaloOptions(string SecretKey);
    public class ZaloClient(HttpClient http, ZaloOptions options, ILogger<ZaloClient> logger) : IZaloClient
    {
        public async Task<ZaloProfile?> GetProfileAsync(string accessToken, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(options.SecretKey))
                throw new InvalidOperationException("Thiếu Zalo:SecretKey");

            var proof = Convert.ToHexString(HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(options.SecretKey),
                Encoding.UTF8.GetBytes(accessToken))).ToLowerInvariant();

            using var request = new HttpRequestMessage(HttpMethod.Get,
                "https://graph.zalo.me/v2.0/me?fields=id,name,picture");
            request.Headers.TryAddWithoutValidation("access_token", accessToken);
            request.Headers.TryAddWithoutValidation("appsecret_proof", proof);

            using var response = await http.SendAsync(request, ct);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            var root = json.RootElement;

            var failed = root.TryGetProperty("error", out var error) && error.GetInt32() != 0;
            if (!response.IsSuccessStatusCode || failed || !root.TryGetProperty("id", out var id))
            {
                logger.LogWarning("Zalo từ chối token: {Message}",
                    root.TryGetProperty("message", out var m) ? m.GetString() : "không rõ");
                return null;
            }

            string? name = root.TryGetProperty("name", out var n) ? n.GetString() : null;
            string? avatar = root.TryGetProperty("picture", out var p)
                && p.TryGetProperty("data", out var d)
                && d.TryGetProperty("url", out var u) ? u.GetString() : null;

            return new ZaloProfile(id.GetString()!, name, avatar);
        }
    }
}
