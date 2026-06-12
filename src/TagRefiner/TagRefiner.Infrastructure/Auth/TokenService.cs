using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Infrastructure.Persistence;

namespace TagRefiner.Infrastructure.Auth;

internal sealed class TokenService(
    TagRefinerDbContext db,
    IOptions<JwtSettings> options)
    : ITokenService
{
    private readonly JwtSettings _jwt = options.Value;

    public async Task<TokenPair> IssueAsync(Guid userId, CancellationToken ct)
    {
        var accessToken = CreateAccessToken(userId);
        var (rawRefreshToken, tokenHash) = GenerateRefreshToken();
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwt.AccessTokenExpiryMinutes);

        var stored = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwt.RefreshTokenExpiryDays),
        };

        await db.RefreshTokens.AddAsync(stored, ct);
        await db.SaveChangesAsync(ct);

        return new TokenPair(accessToken, rawRefreshToken, expiresAt);
    }

    public async Task<IssuedAccessToken?> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = HashToken(refreshToken);
        var stored = await db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (stored is null || !stored.IsActive)
            return null;

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwt.AccessTokenExpiryMinutes);
        return new IssuedAccessToken(CreateAccessToken(stored.UserId), expiresAt);
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken ct)
    {
        var hash = HashToken(refreshToken);
        var stored = await db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (stored is null || !stored.IsActive)
            return;

        stored.Revoke();
        await db.SaveChangesAsync(ct);
    }

    private string CreateAccessToken(Guid userId)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.AccessTokenExpiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static (string raw, string hash) GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var raw = Convert.ToBase64String(bytes);
        return (raw, HashToken(raw));
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}
