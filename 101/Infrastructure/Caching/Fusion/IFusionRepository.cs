namespace _101.Infrastructure.Caching.Fusion;

public interface IFusionRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Boolean> Remove(int id, CancellationToken cancellationToken);
}
