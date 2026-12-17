using MediatR;
using _101.Infrastructure.Caching;
using _101.Infrastructure.Caching.Fusion;
using _101.Infrastructure.ErrorHandling.Exceptions;

namespace _101.Features.Caching.Fusion.Get;

public record FusionCommand(int Id): IRequest<FusionResponse>;

public record FusionResponse(int Id, Product? Product);

public class FusionHandler(IFusionRepository fusionRepository) : IRequestHandler<FusionCommand, FusionResponse>
{
    public async Task<FusionResponse> Handle(FusionCommand request, CancellationToken cancellationToken)
    {
        var products = await fusionRepository.GetAllAsync(cancellationToken);
        var product = await fusionRepository.GetByIdAsync(request.Id, cancellationToken);
        if(product is null)
        {
            throw new ProductNotFoundException(request.Id);
        }
        return new FusionResponse(Id: request.Id, Product: product);
    }
}
