using TagRefiner.Application.Common.Abstractions.Services;

namespace TagRefiner.Infrastructure.Auth;

internal sealed class PasswordHasherService : IPasswordHasher
{
    public string Hash(string plainText) =>
        BCrypt.Net.BCrypt.HashPassword(plainText);

    public bool Verify(string plainText, string hash) =>
        BCrypt.Net.BCrypt.Verify(plainText, hash);
}
