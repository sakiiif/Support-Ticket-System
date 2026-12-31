using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Extensions;

public static class UserRoleExtensions
{
    //SuperAdmin passes every role check. Other roles pass only their own.
    public static bool Satisfies(this UserRole role, UserRole required) =>
        role == UserRole.SuperAdmin || role == required;
}
