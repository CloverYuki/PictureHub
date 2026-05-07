using PictureHub.Domain.Sources;

namespace PictureHub.Infrastructure.Sources;

internal sealed class SourceProviderRegistry(IEnumerable<ISourceProvider> providers) : ISourceProviderRegistry
{
    private readonly IReadOnlyDictionary<string, ISourceProvider> _providers =
        providers.ToDictionary(provider => provider.SourceKey, StringComparer.OrdinalIgnoreCase);

    public ISourceProvider? TryGet(string sourceKey)
    {
        return _providers.TryGetValue(sourceKey, out var provider) ? provider : null;
    }
}
