namespace _101.Infrastructure.DesignPatterns.Factory;

public interface ICompanyFactory
{
    ICompany? CreateCompany(string company);
}
