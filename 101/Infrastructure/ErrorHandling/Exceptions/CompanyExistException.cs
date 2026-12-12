using System.Net;

namespace _101.Infrastructure.ErrorHandling.Exceptions;

public class CompanyExistException: BaseException
{
    public CompanyExistException(string name) : base($"Company with name {name} already exists.", HttpStatusCode.Conflict)
    {
    }
    
}
