namespace _101.Infrastructure.DesignPatterns.Pipeline.Rules;

public interface IRule
{
    bool IsValid { get; }

    int Order { get; }

    Task<MoneyTransferResponse> Validate(MoneyTransferData data);

}
