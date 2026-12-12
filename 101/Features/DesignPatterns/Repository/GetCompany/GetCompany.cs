
using MediatR;
using _101.Infrastructure.DesignPatterns.Repository;

namespace _101.Features.DesignPatterns.Repository.GetCompany;

public sealed record CompanyQuery(int id) : IRequest<Company>;

public class GetCompanyHandler(ICompanyRepository repository) : IRequestHandler<CompanyQuery, Company>
{
    public async Task<Company> Handle(CompanyQuery request, CancellationToken cancellationToken)
    {
        var company = await repository.GetByIdAsync(request.id);
        return company;
    }
}
