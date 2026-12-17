using MediatR;
using _101.Infrastructure.Caching.Fusion;

namespace _101.Features.Caching.Fusion.Delete;

public record FusionDeleteCommand(int Id): IRequest<bool>;

public class FusionDeleteHandler(IFusionRepository fusionRepository) : IRequestHandler<FusionDeleteCommand, bool>
{
    public async Task<bool> Handle(FusionDeleteCommand request, CancellationToken cancellationToken)
    {
        return await fusionRepository.Remove(request.Id, cancellationToken);
        
    }
}
