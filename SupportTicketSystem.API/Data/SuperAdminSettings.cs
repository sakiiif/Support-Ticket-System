namespace SupportTicketSystem.API.Data;

public class SuperAdminSettings
{
    public const string SectionName = "SuperAdmin";

    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
