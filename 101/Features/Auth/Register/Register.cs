using _101.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using _101.Infrastructure.Auth;


namespace _101.Features.Auth.Register;

public record RegisterCommand(string Email, string FullName, string Password): IRequest<RegisterResponse?>;
public record RegisterResponse(Guid Id, string Email, string FullName);

public class RegisterHandler(AppDbContext db, IPasswordHasher<User> passwordHasher) : IRequestHandler<RegisterCommand, RegisterResponse?>
{
    public async Task<RegisterResponse?> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            return null;
        }
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = request.FullName.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        // We store only the hash. PasswordHasher adds a random salt and runs PBKDF2 many times.
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return new RegisterResponse(user.Id, user.Email, user.FullName);
    }
}
