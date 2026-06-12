using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TagRefiner.Api.Hubs;
using TagRefiner.Api.Middleware;
using TagRefiner.Application;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Infrastructure;
using TagRefiner.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSwaggerGen();

builder.Services.AddSignalR();
builder.Services.AddScoped<IAnalysisNotifier, SignalRAnalysisNotifier>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // required for SignalR negotiate
    });
});

var app = builder.Build();

var scope = app.Services.CreateScope();

await MigrateSchema(scope);
ValidateMapping(scope);

app.UseCors("AllowFrontend");

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AnalysisHub>("/hubs/analysis");

app.Run();

static void ValidateMapping(IServiceScope scope)
{
    try
    {
        scope.ServiceProvider.GetRequiredService<AutoMapper.IConfigurationProvider>().AssertConfigurationIsValid();
    }
    catch (Exception ex)
    {
        throw new Exception($"Mapping validation failed. {ex.Message}");
    }
}

static async Task MigrateSchema(IServiceScope scope)
{
    await scope.ServiceProvider.GetRequiredService<TagRefinerDbContext>().Database.MigrateAsync();
}