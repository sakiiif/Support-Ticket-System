namespace SupportTicketSystem.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; private set; }

    public BaseEntity(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
    }
    public void MarkUpdated()
    {
        
        UpdatedAt = DateTime.UtcNow;
    }
}
