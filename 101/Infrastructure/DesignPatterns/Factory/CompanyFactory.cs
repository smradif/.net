namespace _101.Infrastructure.DesignPatterns.Factory;

public class CompanyFactory(IServiceProvider serviceProvider): ICompanyFactory
{
    public ICompany? CreateCompany(string company)
    {
        return company switch
        {
            "Microsoft" => serviceProvider.GetRequiredService<MicrosoftCompany>(),
            "Apple" => serviceProvider.GetRequiredService<AppleCompany>(),
            _ => null
        };
    }
}
