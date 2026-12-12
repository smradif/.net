using Microsoft.EntityFrameworkCore;

using _101.Infrastructure.ErrorHandling.Exceptions;
using _101.Persistence;

namespace _101.Infrastructure.DesignPatterns.Repository;

public class CompanyRepository(AppDbContext context) : ICompanyRepository
{
    public async Task<Company> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Set<Company>()
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken) ?? throw new CompanyNotFoundException(id);
    }

    public async Task<Company?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.Set<Company>()
            .Include(c => c.Addresses)
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public async Task AddAsync(Company company)
    {
        context.Set<Company>().Add(company);
        await context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int companyId)
    {
        var company = await context.Set<Company>().FindAsync(companyId) ?? throw new CompanyNotFoundException(companyId);
        context.Set<Company>().Remove(company);
        await context.SaveChangesAsync();
    }
}
