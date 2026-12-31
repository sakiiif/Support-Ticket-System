using Microsoft.AspNetCore.Identity;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly IPasswordHasher<User> _hasher;

    public PasswordHasher(IPasswordHasher<User> hasher)
    {
        _hasher = hasher;
    }

    // Identity's default hasher does not use the user argument.
    public string Hash(string password) => _hasher.HashPassword(null!, password);
}
