namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public class NameRule : IRule
{
    public int Order => 50;

    public bool IsValid { get; private set; }

    public async Task<MoneyTransferResponse> Validate(MoneyTransferData data)
    {
        if (String.IsNullOrWhiteSpace(data.Name))
        {
            return new MoneyTransferResponse("Name rule validation failed. User must have a valid name");
        }
        IsValid = true;
        return new MoneyTransferResponse("Name rule validated successfully.");
    }
}
