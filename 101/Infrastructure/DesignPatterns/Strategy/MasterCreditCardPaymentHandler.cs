
namespace _101.Infrastructure.DesignPatterns.Strategy;

public class MasterCreditCardPaymentHandler : IPaymentHandler
{
    public static PaymentMethod Method => PaymentMethod.MasterCard;

    public double CalculateAmount(double amount)
    {
        return amount + amount * 0.05;
    }
}
