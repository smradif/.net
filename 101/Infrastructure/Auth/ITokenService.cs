using _101.Features.Auth;

namespace _101.Infrastructure.Auth
{
    public interface ITokenService
    {
        AccessToken CreateToken(User user);
    }
}
