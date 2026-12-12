using Microsoft.Extensions.DependencyInjection;
using _101.Features.DesignPatterns.Factory;
using _101.Infrastructure.DesignPatterns.Factory;
using _101.Infrastructure.DesignPatterns.Pipeline;
using _101.Infrastructure.DesignPatterns.Pipeline.Rules;
using _101.Infrastructure.DesignPatterns.Strategy;

namespace _101.Tests;

[TestClass]
public sealed class DesignPatternsTests
{
    [TestMethod]
    public void CompanyFactoryReturnsRegisteredCompaniesAndNullForUnknownName()
    {
        var services = new ServiceCollection();
        services.AddSingleton<AppleCompany>();
        services.AddSingleton<MicrosoftCompany>();
        using var provider = services.BuildServiceProvider();

        var factory = new CompanyFactory(provider);

        Assert.AreEqual("Apple Inc.", factory.CreateCompany("Apple")?.Name);
        Assert.AreEqual("Microsoft", factory.CreateCompany("Microsoft")?.Name);
        Assert.IsNull(factory.CreateCompany("Unknown"));
    }

    [TestMethod]
    public void FactoryHandlerCreatesExpectedResponse()
    {
        var companyFactory = new FakeCompanyFactory(new AppleCompany());

        var response = new FactoryHandler(companyFactory).Handle(new FactoryCommand("Apple"), CancellationToken.None).Result;

        Assert.AreEqual("Company created: Apple Inc., Website: https://www.apple.com", response?.message);
        Assert.IsNull(new FactoryHandler(new FakeCompanyFactory(null)).Handle(new FactoryCommand("Unknown"), CancellationToken.None).Result);
    }

    [TestMethod]
    public void PaymentHandlersApplyTheirFees()
    {
        Assert.AreEqual(100d, new DebitPaymentHandler().CalculateAmount(100d));
        Assert.AreEqual(102d, new VisaCreditCardPaymentHandler().CalculateAmount(100d), 0.0001);
        Assert.AreEqual(105d, new MasterCreditCardPaymentHandler().CalculateAmount(100d), 0.0001);
    }

    [TestMethod]
    public async Task PipelineRulesReturnExpectedResults()
    {
        var valid = new MoneyTransferData { Name = "Ada", Age = 25, Amount = 100, Country = "USA", Currency = "USD" };

        Assert.IsTrue((await new CountryRule().Validate(valid)).message.Contains("successfully"));
        Assert.IsTrue((await new AgeRule().Validate(valid)).message.Contains("successfully"));
        Assert.IsTrue((await new AmountRule().Validate(valid)).message.Contains("successfully"));
        Assert.IsTrue((await new CurrencyRule().Validate(valid)).message.Contains("successfully"));
        Assert.IsTrue((await new NameRule().Validate(valid)).message.Contains("successfully"));

        Assert.IsFalse((await new AgeRule().Validate(new MoneyTransferData { Name = "Ada", Age = 17, Amount = 100, Country = "USA", Currency = "USD" })).message.Contains("successfully"));
        Assert.IsFalse((await new AmountRule().Validate(new MoneyTransferData { Name = "Ada", Age = 25, Amount = 5, Country = "USA", Currency = "USD" })).message.Contains("successfully"));
        Assert.IsFalse((await new CountryRule().Validate(new MoneyTransferData { Name = "Ada", Age = 25, Amount = 100, Country = "FR", Currency = "USD" })).message.Contains("successfully"));
        Assert.IsFalse((await new CurrencyRule().Validate(new MoneyTransferData { Name = "Ada", Age = 25, Amount = 100, Country = "USA", Currency = "JPY" })).message.Contains("successfully"));
        Assert.IsFalse((await new NameRule().Validate(new MoneyTransferData { Name = " ", Age = 25, Amount = 100, Country = "USA", Currency = "USD" })).message.Contains("successfully"));
    }

    [TestMethod]
    public async Task ProcessMoneyTransferReturnsLinkContainingGuid()
    {
        var link = await ProcessMoneyTransfer.GetTransferLink(new MoneyTransferData());

        Assert.IsTrue(link.StartsWith("http://www.money-transfer.com/", StringComparison.Ordinal));
        Assert.IsTrue(Guid.TryParse(link.Split('/').Last(), out _));
    }

    private sealed class FakeCompanyFactory(ICompany? company) : ICompanyFactory
    {
        public ICompany? CreateCompany(string companyName) => company;
    }
}
