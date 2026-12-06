namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public class CurrencyRule : IRule
{
    public int Order => 40;

    public bool IsValid { get; private set; }

    public async Task<MoneyTransferResponse> Validate(MoneyTransferData data)
    {
        var allowedCurrencies = new List<string> { "USD", "EUR", "GBP" };

        if (!allowedCurrencies.Contains(data.Currency))
        {
            return new MoneyTransferResponse($"Currency '{data.Currency}' is not allowed.");
        }
        IsValid = true;
        return new MoneyTransferResponse("Currency rule validated successfully.");
    }
}
