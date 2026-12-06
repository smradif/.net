
namespace _101.Infrastructure.DesignPatterns.Strategy;

public interface IPaymentHandler
{
    static abstract PaymentMethod Method { get; }

    double CalculateAmount(double amount);
}
