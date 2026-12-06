


using _101.Infrastructure.Auth;
using _101.Persistence;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _101.Features.Auth.Login;

public record LoginCommand(string Email, string Password): IRequest<LoginResponse>;

public sealed record LoginResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc);

public class LoginHandler(AppDbContext db, IPasswordHasher<User> passwordHasher, ITokenService tokenService): IRequestHandler<LoginCommand,LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null)
        {
            //logger.LogWarning("Login failed: unknown email");
            return null;
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            // Never log the password or the token.
            //logger.LogWarning("Login failed: wrong password for user {UserId}", user.Id);
            return null;
        }

        var token = tokenService.CreateToken(user);
        //logger.LogInformation("User {UserId} logged in", user.Id);

        return new LoginResponse(token.Value, "Bearer", token.ExpiresAtUtc);
    }
}

