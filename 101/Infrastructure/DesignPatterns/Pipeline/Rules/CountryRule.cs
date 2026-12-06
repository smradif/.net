namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public class CountryRule : IRule
{
    public int Order => 10;

    public bool IsValid { get; private set; }

    public async Task<MoneyTransferResponse> Validate(MoneyTransferData data)
    {
        var allowedCountries = new List<string> { "USA", "Canada", "UK" };

        if (!allowedCountries.Contains(data.Country))
        {
            return new MoneyTransferResponse("Country rule validation failed. Country not allowed.");
        }
        IsValid = true;
        return new MoneyTransferResponse("Country rule validated successfully.");
    }
}

