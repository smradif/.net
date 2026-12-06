
namespace _101.Infrastructure.DesignPatterns.Strategy;

public class VisaCreditCardPaymentHandler : IPaymentHandler
{
    public static PaymentMethod Method => PaymentMethod.VisaCard;

    public double CalculateAmount(double amount)
    {
        return amount + amount * 0.02;
    }
}
