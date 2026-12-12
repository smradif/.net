using System.Net;
using System.Text;
using _101.Features.Endpoints.Holidays;
using _101.Infrastructure.ErrorHandling.Exceptions;
using _101.Infrastructure.Http;

namespace _101.Tests;

[TestClass]
public sealed class HttpAndExceptionTests
{
    [TestMethod]
    public async Task HolidaysClientReturnsParsedHolidays()
    {
        var json = "[{\"date\":\"2026-01-01\",\"localName\":\"New Year\",\"name\":\"New Year's Day\",\"countryCode\":\"US\"}]";
        using var http = new HttpClient(new StubHandler(HttpStatusCode.OK, json));
        http.BaseAddress = new Uri("https://example.test/");

        var result = await new HolidaysClient(http).GetPublicHolidaysAsync(2026, "US", CancellationToken.None);

        Assert.AreEqual(HttpStatusCode.OK, result.Status);
        Assert.AreEqual(1, result.Holidays.Count);
        Assert.AreEqual("New Year", result.Holidays[0].LocalName);
    }

    [TestMethod]
    public async Task HolidaysClientReturnsEmptyListForNoContent()
    {
        using var http = new HttpClient(new StubHandler(HttpStatusCode.NoContent, ""));
        http.BaseAddress = new Uri("https://example.test/");

        var result = await new HolidaysClient(http).GetPublicHolidaysAsync(2026, "ZZ", CancellationToken.None);

        Assert.AreEqual(HttpStatusCode.NoContent, result.Status);
        Assert.AreEqual(0, result.Holidays.Count);
    }

    [TestMethod]
    public async Task GetPublicHolidaysHandlerDelegatesToClient()
    {
        using var http = new HttpClient(new StubHandler(HttpStatusCode.OK, "[]"));
        http.BaseAddress = new Uri("https://example.test/");

        var result = await new GetPublicHolidaysHandler(new HolidaysClient(http))
            .Handle(new GetPublicHolidaysQuery(2026, "US"), CancellationToken.None);

        Assert.AreEqual(HttpStatusCode.OK, result.Status);
        Assert.AreEqual(0, result.Holidays.Count);
    }

    [TestMethod]
    public void ExceptionsExposeMessageAndStatusCode()
    {
        var baseException = new BaseException("failure", HttpStatusCode.BadRequest);
        var companyException = new CompanyNotFoundException(Guid.Empty);

        Assert.AreEqual("failure", baseException.Message);
        Assert.AreEqual(HttpStatusCode.BadRequest, baseException.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, companyException.StatusCode);
        Assert.IsTrue(companyException.Message.Contains("00000000-0000-0000-0000-000000000000"));
    }

    private sealed class StubHandler(HttpStatusCode statusCode, string content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
        }
    }
}
