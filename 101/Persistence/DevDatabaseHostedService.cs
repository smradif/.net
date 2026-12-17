using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

namespace _101.Persistence;

public class DevDatabaseHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly MsSqlContainer _dbContainer;

    public DevDatabaseHostedService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _dbContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU12-ubuntu-22.04")
            // Optional: Strong password (MsSqlBuilder sets a default if omitted)
            //.WithPassword("YourStrong!Passw0rd")
            // Optional: Bind to fixed host port 14333 for SSMS / Azure Data Studio
            .WithPortBinding(14333, 1433)
            .Build();
    }

    public string ConnectionString => _dbContainer.GetConnectionString();

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // 1. Start SQL Server container (takes ~5-10 seconds on first boot)
        await _dbContainer.StartAsync(cancellationToken);

        // 2. Apply EF Core migrations and seed Products
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync(cancellationToken);
        await DevDatabaseSeeder.SeedProductsAsync(context, cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _dbContainer.DisposeAsync();
    }
}
