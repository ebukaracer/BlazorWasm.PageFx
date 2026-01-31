using Microsoft.Extensions.DependencyInjection;

namespace Racer.BlazorWasm.PageFx.Services;

/// <summary>
/// Provides extension methods for registering services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds <see cref="PageFxService"/> to the service collection with a scoped lifetime.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
    /// <param name="options">An optional action to configure <see cref="PageFxOptions"/>.</param>
    /// <returns>An updated <see cref="IServiceCollection"/> with this service.</returns>
    public static IServiceCollection AddPageFxService(this IServiceCollection services,
        Action<PageFxOptions>? options = null)
    {
        if (options != null)
            services.Configure(options);

        services.AddScoped<PageFxService>();
        return services;
    }
}