using Microsoft.EntityFrameworkCore;
using Xunit;

namespace _101.IntegrationTests;

public sealed class DatabaseMigrationsTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task InitializeAsync_AppliesMigrationsFromApiProject()
    {
        await using var dbContext = fixture.CreateDbContext();
        var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();

        Assert.Contains("20261205142547_InitialMigration", appliedMigrations);
        Assert.Contains("20261210195833_AddCompany", appliedMigrations);
    }
}
