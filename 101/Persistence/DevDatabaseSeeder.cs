using _101.Infrastructure.Caching;
using _101.Infrastructure.DesignPatterns.Repository;
using Microsoft.EntityFrameworkCore;

namespace _101.Persistence;

public static class DevDatabaseSeeder
{
    private const int ProductCount = 10_000;
    private const int BatchSize = 10_000;

    public static async Task SeedProductsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var autoDetectChangesEnabled = context.ChangeTracker.AutoDetectChangesEnabled;
        context.ChangeTracker.AutoDetectChangesEnabled = false;

        try
        {
            for (var start = 1; start <= ProductCount; start += BatchSize)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var end = Math.Min(start + BatchSize - 1, ProductCount);
                var products = new Product[end - start + 1];

                for (var i = start; i <= end; i++)
                {
                    products[i - start] = new Product
                    {
                        Name = $"Product {i}",
                        Price = (i % 10_000) / 100m,
                        Stock = i % 500
                    };
                }

                context.Products.AddRange(products);
                await context.SaveChangesAsync(cancellationToken);
                context.ChangeTracker.Clear();
            }
        }
        finally
        {
            context.ChangeTracker.AutoDetectChangesEnabled = autoDetectChangesEnabled;
        }
    }
}
