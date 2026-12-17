using MediatR;
using _101.Infrastructure.Caching;
using _101.Infrastructure.Caching.Fusion;
using _101.Infrastructure.ErrorHandling.Exceptions;

namespace _101.Features.Caching.Fusion;

public record NoCachingCommand(int Id) : IRequest<NoCachingResponse>;

public record NoCachingResponse(int Id, Product? Product);

public class NoCachingHandler(IFusionRepository fusionRepository) : IRequestHandler<NoCachingCommand, NoCachingResponse>
{
    public async Task<NoCachingResponse> Handle(NoCachingCommand request, CancellationToken cancellationToken)
    {
        var products = await fusionRepository.GetAllAsync(cancellationToken);
        var product = await fusionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
        {
            throw new ProductNotFoundException(request.Id);
        }
        return new NoCachingResponse(Id: request.Id, Product: product);
    }
}
