using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities;

public class TicketHistory : BaseEntity
{
    public Guid TicketId { get; set; }
    public Guid ActorId { get; set; }
    public TicketChangeType ChangeType { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    public TicketHistory() : base(Guid.NewGuid()) { }
}
