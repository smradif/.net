namespace _101.Infrastructure.Caching.NoCaching;

public interface INoCachingRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
