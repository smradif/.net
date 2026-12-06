namespace _101.Infrastructure.DesignPatterns.Pipeline;

public class MoneyTransferData
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public double Amount { get; set; }

    public string Country { get; set; } = "";
    public string Currency { get; set; } = "";  
}

public record MoneyTransferResponse(string message);
