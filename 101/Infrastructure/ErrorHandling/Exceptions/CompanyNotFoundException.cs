using System.Net;

namespace _101.Infrastructure.ErrorHandling.Exceptions;

public class CompanyNotFoundException: BaseException
{
    public CompanyNotFoundException(Guid id) : base($"Company with ID {id} not found.", HttpStatusCode.NotFound)
    {
    }
    public CompanyNotFoundException(int id) : base($"Company with ID {id} not found.", HttpStatusCode.NotFound)
    {
    }
}
