using System.Text.Json.Serialization;

namespace _101.Infrastructure.DesignPatterns.Strategy
{
    public enum PaymentMethod
    {
        Unknown = 0,
        DebitCard = 1,
        VisaCard = 2,
        MasterCard = 3
    }
}
