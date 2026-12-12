using _101.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.MsSql;

namespace _101.IntegrationTests;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        container.StartAsync().GetAwaiter().GetResult();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(container.GetConnectionString())
            .Options;
        var context = new AppDbContext(options);

        context.Database.Migrate();

        return context;
    }
}
