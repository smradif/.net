using _101.Infrastructure.DesignPatterns.Factory;
using MediatR;

namespace _101.Features.DesignPatterns.Factory;

public record FactoryCommand(string name): IRequest<FactoryResponse?>;

public record FactoryResponse(string message);

public class FactoryHandler(ICompanyFactory companyFactory) : IRequestHandler<FactoryCommand, FactoryResponse?>
{
    public async Task<FactoryResponse?> Handle(FactoryCommand request, CancellationToken cancellationToken)
    {
        var company = companyFactory.CreateCompany(request.name);

        if (company is null)
        {
            return null;
        }
        var message = $"Company created: {company.Name}, Website: {company.Website}";

        return await Task.FromResult(new FactoryResponse(message));
    }
}
