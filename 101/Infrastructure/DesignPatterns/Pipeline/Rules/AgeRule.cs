namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public class AgeRule : IRule
{
    public int Order => 20;

    public bool IsValid { get; private set; }

    public async Task<MoneyTransferResponse> Validate(MoneyTransferData data)
    {
        if (data.Age < 18)
        {
            return new MoneyTransferResponse("Age rule validation failed. User must be at least 18 years old.");
        }
        IsValid = true;
        return new MoneyTransferResponse("Age rule validated successfully.");
    }
}
