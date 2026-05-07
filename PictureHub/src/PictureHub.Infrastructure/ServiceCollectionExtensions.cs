using Microsoft.Extensions.DependencyInjection;
using PictureHub.Domain.Sources;
using PictureHub.Infrastructure.Sources;

namespace PictureHub.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPictureHubInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ISourceProvider, NullSourceProvider>();
        services.AddSingleton<ISourceProviderRegistry, SourceProviderRegistry>();

        return services;
    }
}
