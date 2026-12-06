namespace _101.Infrastructure.DesignPatterns.Strategy;

public sealed class DebitPaymentHandler : IPaymentHandler
{
    public static PaymentMethod Method => PaymentMethod.DebitCard;

    public double CalculateAmount(double amount)
    {
        return amount;
    }
}
