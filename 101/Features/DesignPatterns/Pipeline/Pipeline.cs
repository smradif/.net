using _101.Infrastructure.DesignPatterns.Pipeline;
using _101.Infrastructure.DesignPatterns.Pipeline.Rules;
using _101.Infrastructure.Endpoints;
using MediatR;

namespace _101.Features.DesignPatterns.Pipeline;

public record PipelineCommand(string name, int age, double amount, string currency, string country) : IRequest<PipelineResponse>;

public record PipelineResponse(string Result);

public class PipelineHandler(IServiceProvider serviceProvider) : IRequestHandler<PipelineCommand, PipelineResponse>
{
    public async Task<PipelineResponse> Handle(PipelineCommand request, CancellationToken cancellationToken)
    {
        var moneyTransferData = new MoneyTransferData { Age = request.age, Name = request.name, Amount = request.amount, Currency = request.currency, Country = request.country };

        var rules = serviceProvider.GetRequiredService<IEnumerable<IRule>>().OrderBy(rule => rule.Order).ToList();

        foreach (var rule in rules)
        {
            var validationResponse = await rule.Validate(moneyTransferData);
            if (!rule.IsValid)
            {
                return new PipelineResponse($"Validation failed: {validationResponse.message}");
            }
        }
        var link = await ProcessMoneyTransfer.GetTransferLink(moneyTransferData);

        return new PipelineResponse("Use this link to complete your application: " + link);
    }
}
