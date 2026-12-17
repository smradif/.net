using Microsoft.EntityFrameworkCore;
using ZiggyCreatures.Caching.Fusion;
using _101.Persistence;

namespace _101.Infrastructure.Caching.Fusion;

public class FusionRepository(AppDbContext context, IFusionCache cache) : IFusionRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await cache.GetOrSetAsync("get-all-products-key", async token =>
        {
            var products = await context.Products.AsNoTracking().ToListAsync(token);
            return products;
        },
        token: cancellationToken);

        return products;
    }


    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var key = CacheKeys.GetById(id);

        var product = await cache.GetOrSetAsync(key, token =>
        {
            var product = context.Products.AsNoTracking().Where(p => p.Id == id).SingleOrDefaultAsync(cancellationToken);
            return product;
        }, token: cancellationToken);

        return product;
    }

    public async Task<bool> Remove(int id, CancellationToken cancellationToken)
    {
        // Old way
        //try
        //{
        //    var product = new Product({ Id = id });
        //    var productEntity = context.Attach(product);
        //    productEntity.State = EntityState.Deleted;

        //    await context.SaveChangesAsync(cancellationToken);

        //    return true;
        //}
        //catch (Exception e)
        //{
        //    return false;
        //}
        try
        {
            await context.Products.Where(p => p.Id == id).ExecuteDeleteAsync(cancellationToken);

            var key = CacheKeys.GetById(id);

            await cache.RemoveAsync(key);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
