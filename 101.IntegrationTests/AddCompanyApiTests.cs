using System.Net;
using System.Net.Http.Json;
using _101.Infrastructure.DesignPatterns.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace _101.IntegrationTests;

public sealed class AddCompanyApiTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task AddCompanyThenGetCompany_ReturnsThePersistedCompany()
    {
        using var factory = new CompanyApiFactory(fixture.ConnectionString);
        using var client = factory.CreateClient();
        var companyName = $"Integration Test Company {Guid.NewGuid():N}";

        var createResponse = await client.PostAsJsonAsync("/api/design-patterns/company", new
        {
            name = companyName,
            addresses = Array.Empty<CompanyAddress>()
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdCompany = await createResponse.Content.ReadFromJsonAsync<Company>();
        Assert.NotNull(createdCompany);

        var getResponse = await client.GetAsync($"/api/design-patterns/company/{createdCompany.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetchedCompany = await getResponse.Content.ReadFromJsonAsync<Company>();
        Assert.NotNull(fetchedCompany);
        Assert.Equal(createdCompany.Id, fetchedCompany.Id);
        Assert.Equal(companyName, fetchedCompany.Name);
    }

    private sealed class CompanyApiFactory(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:101App"] = connectionString,
                    ["Jwt:SigningKey"] = "integration-test-signing-key-with-32-chars",
                    ["ExternalApis:Holidays:BaseUrl"] = "https://date.nager.at/",
                    ["ExternalApis:SmsGateway:BaseUrl"] = "https://postman-echo.com/"
                }));
        }
    }
}
