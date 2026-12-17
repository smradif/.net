using System.Net;

namespace _101.Infrastructure.ErrorHandling.Exceptions;

public class ProductNotFoundException: BaseException
{
    public ProductNotFoundException(int id) : base($"Product with ID {id} not found.", HttpStatusCode.NotFound)
    {
    }
}
