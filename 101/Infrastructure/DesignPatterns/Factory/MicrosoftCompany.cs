namespace _101.Infrastructure.DesignPatterns.Factory;

public class MicrosoftCompany: ICompany
{
    public string ID => "Microsoft";
    public string Name { get; set; } = "Microsoft";
    public string Website { get; set; } = "https://www.microsoft.com";

}
