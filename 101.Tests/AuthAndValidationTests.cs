using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using _101.Features.Auth;
using _101.Features.Auth.Login;
using _101.Features.Auth.Register;
using _101.Infrastructure.Auth;

namespace _101.Tests;

[TestClass]
public sealed class AuthAndValidationTests
{
    [TestMethod]
    public void LoginValidatorRejectsEmptyEmailAndPassword()
    {
        var result = new LoginValidator().Validate(new LoginCommand("", ""));

        Assert.AreEqual(2, result.Errors.Count);
    }

    [TestMethod]
    public void RegisterValidatorEnforcesEmailNameAndPasswordRules()
    {
        var result = new RegisterValidator().Validate(new RegisterCommand("bad", "", "short"));

        Assert.IsTrue(result.Errors.Count >= 4);
    }

    [TestMethod]
    public void RegisterValidatorAcceptsValidCommand()
    {
        var result = new RegisterValidator().Validate(new RegisterCommand("user@example.com", "Ada Lovelace", "Password1"));

        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public void CurrentUserReadsClaimsAndHandlesMissingContext()
    {
        var accessor = new HttpContextAccessor();
        Assert.IsFalse(new CurrentUser(accessor).IsAuthenticated);

        var id = Guid.NewGuid();
        var identity = new ClaimsIdentity([
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, "ada@example.com"),
            new Claim(JwtRegisteredClaimNames.Name, "Ada Lovelace")
        ], "Test");
        accessor.HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        var currentUser = new CurrentUser(accessor);
        Assert.IsTrue(currentUser.IsAuthenticated);
        Assert.AreEqual(id, currentUser.UserId);
        Assert.AreEqual("ada@example.com", currentUser.Email);
        Assert.AreEqual("Ada Lovelace", currentUser.Name);
    }

    [TestMethod]
    public void TokenServiceCreatesTokenWithConfiguredExpiry()
    {
        var options = Options.Create(new JwtOptions
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            SigningKey = "0123456789abcdef0123456789abcdef",
            ExpiryMinutes = 30
        });
        var now = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var tokenService = new TokenService(options, new FixedTimeProvider(now));

        var token = tokenService.CreateToken(new User
        {
            Id = Guid.NewGuid(),
            Email = "ada@example.com",
            FullName = "Ada Lovelace"
        });

        Assert.IsFalse(string.IsNullOrWhiteSpace(token.Value));
        Assert.AreEqual(now.AddMinutes(30).UtcDateTime, token.ExpiresAtUtc);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
