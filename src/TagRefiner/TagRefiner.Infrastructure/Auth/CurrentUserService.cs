using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TagRefiner.Application.Common.Abstractions.Services;

namespace TagRefiner.Infrastructure.Auth;

internal sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid UserId
    {
        get
        {
            var sub = accessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (sub is null || !Guid.TryParse(sub, out var id))
                throw new InvalidOperationException("No authenticated user in the current request context.");

            return id;
        }
    }
}
