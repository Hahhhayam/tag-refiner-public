using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Infrastructure.Auth;
using TagRefiner.Infrastructure.Messaging;
using TagRefiner.Infrastructure.Persistence;
using TagRefiner.Infrastructure.Persistence.Interceptors;
using TagRefiner.Infrastructure.Persistence.Repositories;

namespace TagRefiner.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TagRefinerDbContext>(opts =>
            opts.UseSqlServer(
                    configuration.GetConnectionString("Default"),
                    sql => sql.MigrationsAssembly(typeof(TagRefinerDbContext).Assembly.FullName))
                // CreatedAt is stamped on insert, UpdatedAt on insert + every update —
                // split into two interceptors since they react to different EntityState
                // sets and own different shadow properties (see Persistence/Interceptors).
                .AddInterceptors(new CreatedAtInterceptor(), new UpdatedAtInterceptor()));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TagRefinerDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IResumeAnalysisRepository, ResumeAnalysisRepository>();

        services.AddScoped<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUserService>();

        // Message queue
        services.Configure<RabbitMqSettings>(configuration.GetSection(RabbitMqSettings.Section));
        services.AddSingleton<ISkillRecognizerService, RabbitMqSkillRecognizerService>();
        services.AddSingleton<ISkillLevelClassifier, RabbitMqSkillLevelClassifier>();

        var jwtSection = configuration.GetSection(JwtSettings.Section);
        services.Configure<JwtSettings>(jwtSection);
        var jwtSettings = jwtSection.Get<JwtSettings>()!;

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ClockSkew = TimeSpan.Zero,
                };

                // SignalR WebSocket/SSE transports cannot set HTTP headers, so the client
                // passes the JWT as ?access_token=<token> on negotiate/connect.
                opts.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        var token = ctx.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token) &&
                            ctx.Request.Path.StartsWithSegments("/hubs"))
                        {
                            ctx.Token = token;
                        }
                        return Task.CompletedTask;
                    },
                };
            });

        services.AddAuthorization();

        return services;
    }
}
