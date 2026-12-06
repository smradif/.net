using MediatR;
using _101.Infrastructure.DesignPatterns.Strategy;

namespace _101.Features.DesignPatterns.Strategy;

public record StrategyCommand(double Amount, PaymentMethod PaymentMethod) : IRequest<StratgeyResponse?>;

public record StratgeyResponse(double fullAmount, string message);

public class StrategyHandler(IServiceProvider serviceProvider) : IRequestHandler<StrategyCommand, StratgeyResponse?>
{
    public async Task<StratgeyResponse?> Handle(StrategyCommand request, CancellationToken cancellationToken)
    {
        if(request.PaymentMethod == PaymentMethod.Unknown)
        {
            return null;
        }
        var paymentHandler = (IPaymentHandler)serviceProvider.GetRequiredKeyedService(
            typeof(IPaymentHandler), request.PaymentMethod);
        if (paymentHandler is null)
        {
            return null;
        }
        var fullAmount = paymentHandler.CalculateAmount(request.Amount);
        var response = new StratgeyResponse(fullAmount, $"Payment processed using {request.PaymentMethod} and the final amount is: {fullAmount}.");

        return await Task.FromResult(response);
    }
}
