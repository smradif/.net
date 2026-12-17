using _101.Persistence;
using Microsoft.EntityFrameworkCore;

namespace _101.Infrastructure.Caching.NoCaching;

public class NoCachingRepository(AppDbContext context) : INoCachingRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Products.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Products.AsNoTracking().Where(p => p.Id == id).SingleOrDefaultAsync(cancellationToken);
    }
}
