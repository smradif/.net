using _101.Infrastructure.DesignPatterns.Repository;
using _101.Infrastructure.ErrorHandling.Exceptions;
using MediatR;

namespace _101.Features.DesignPatterns.Repository.AddCompany;

public record AddCompanyCommand(string Name, List<CompanyAddress> Addresses) : IRequest<Company>;

public class AddCompanyHandler(ICompanyRepository repository) : IRequestHandler<AddCompanyCommand, Company>
{

    public async Task<Company> Handle(AddCompanyCommand request, CancellationToken cancellationToken)
    {
        var existingCompany = await repository.GetByNameAsync(request.Name, cancellationToken);
        if (existingCompany is not null)
        {
            throw new CompanyExistException(request.Name);
        }
        var company = new Company { Name = request.Name, Addresses = request.Addresses };
        await repository.AddAsync(company);
        return company;
    }
}
