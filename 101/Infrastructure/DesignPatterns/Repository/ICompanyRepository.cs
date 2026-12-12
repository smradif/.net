namespace _101.Infrastructure.DesignPatterns.Repository;

public interface ICompanyRepository
{
    Task<Company> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Company?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task AddAsync(Company company);

    Task RemoveAsync(int companyId);
}
