namespace _101.Infrastructure.DesignPatterns.Factory;

public class AppleCompany : ICompany
{
    public string ID => "APPLE";

    public AppleCompany()
    {
        Name = "Apple Inc.";
        Website = "https://www.apple.com";
    }
    public string Name { get; set; }
    public string Website { get; set; }
}
