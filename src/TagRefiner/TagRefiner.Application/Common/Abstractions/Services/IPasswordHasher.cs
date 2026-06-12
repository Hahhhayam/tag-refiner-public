namespace TagRefiner.Application.Common.Abstractions.Services;

/// <summary>
/// BCrypt-based password hashing. Implemented by Infrastructure (rule 2).
/// </summary>
public interface IPasswordHasher
{
    string Hash(string plainText);
    bool Verify(string plainText, string hash);
}
