using _101.Infrastructure.Http;
using MediatR;

namespace _101.Features.Endpoints.Holidays;

public record GetPublicHolidaysQuery(int Year, string CountryCode) : IRequest<HolidaysResult>;


public sealed class GetPublicHolidaysHandler(HolidaysClient holidaysClient) : IRequestHandler<GetPublicHolidaysQuery, HolidaysResult>
{
    public async Task<HolidaysResult> Handle(GetPublicHolidaysQuery request, CancellationToken cancellationToken)
    {
        return await holidaysClient.GetPublicHolidaysAsync(request.Year, request.CountryCode, cancellationToken);
    }
}
