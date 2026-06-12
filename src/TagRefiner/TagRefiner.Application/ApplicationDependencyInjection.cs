using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Behaviors;
using TagRefiner.Application.Common.Services.ContextCollectors;

namespace TagRefiner.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ApplicationDependencyInjection).Assembly));

        services.AddAutoMapper(cfg =>
            cfg.AddMaps(typeof(ApplicationDependencyInjection).Assembly));

        services.AddValidatorsFromAssembly(typeof(ApplicationDependencyInjection).Assembly);

        // Pipeline order: Logging → Validation → Handler
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient<IContextCollector, RadiusContextCollector>();

        return services;
    }
}
