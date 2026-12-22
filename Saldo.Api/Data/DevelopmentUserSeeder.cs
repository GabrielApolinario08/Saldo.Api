using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Saldo.Api.Domain.Entities;

namespace Saldo.Api.Data;

public static class DevelopmentUserSeeder
{
    public static async Task SeedAsync(
        SaldoDbContext dbContext,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var name = configuration["DevelopmentUser:Name"];
        var email = configuration["DevelopmentUser:Email"];
        var password = configuration["DevelopmentUser:Password"];

        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (await dbContext.Users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            return;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
