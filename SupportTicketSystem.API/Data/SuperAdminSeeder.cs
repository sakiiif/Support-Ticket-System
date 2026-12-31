using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.API.Data;

public class SuperAdminSeeder
{
    private const int MinPasswordLength = 12;

    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly SuperAdminSettings _settings;
    private readonly ILogger<SuperAdminSeeder> _logger;

    public SuperAdminSeeder(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IOptions<SuperAdminSettings> settings,
        ILogger<SuperAdminSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        // Never overwrite an existing SuperAdmin from configuration.
        if (await _context.Users.AnyAsync(u => u.Role == UserRole.SuperAdmin))
            return;

        if (string.IsNullOrWhiteSpace(_settings.FullName) ||
            string.IsNullOrWhiteSpace(_settings.Email) ||
            string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new InvalidOperationException(
                "No SuperAdmin exists. Set SuperAdmin:FullName, SuperAdmin:Email and SuperAdmin:Password.");
        }

        if (_settings.Password.Length < MinPasswordLength)
            throw new InvalidOperationException(
                $"SuperAdmin:Password must be at least {MinPasswordLength} characters.");

        var email = _settings.Email.Trim().ToLowerInvariant();

        // Do not silently promote an existing account.
        if (await _context.Users.AnyAsync(u => u.Email == email))
            throw new InvalidOperationException($"SuperAdmin email '{email}' belongs to another account.");

        _context.Users.Add(new User
        {
            FullName = _settings.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(_settings.Password),
            Role = UserRole.SuperAdmin
        });
        await _context.SaveChangesAsync();

        _logger.LogInformation("SuperAdmin account created.");
    }
}
