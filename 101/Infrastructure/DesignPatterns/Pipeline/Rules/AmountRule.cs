namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public class AmountRule : IRule
{
    public int Order => 30;

    public bool IsValid { get; private set; }

    public async Task<MoneyTransferResponse> Validate(MoneyTransferData data)
    {
        if(data.Amount <= 5)
        {
            return new MoneyTransferResponse("Amount must be greater than five.");
        }
        IsValid = true;
        return new MoneyTransferResponse("Amount rule validated successfully.");
    }
}
