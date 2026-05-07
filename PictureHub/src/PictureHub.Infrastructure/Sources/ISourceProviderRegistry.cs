using PictureHub.Domain.Sources;

namespace PictureHub.Infrastructure.Sources;

public interface ISourceProviderRegistry
{
    ISourceProvider? TryGet(string sourceKey);
}
