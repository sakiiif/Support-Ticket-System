# Support Ticket System

## ER Diagram

![ER diagram](./ER_Diagram.png)

## Entity Relationships

```text
One-to-many (1 : N)
User (customer)  -> Ticket             creates          [Ticket.CustomerId]
User (agent)     -> Ticket             handles, optional [Ticket.AssignedAgentId]
Category         -> Ticket             classifies       [Ticket.CategoryId]
Category         -> Category           parent, optional [Category.ParentId]
Ticket           -> TicketAssignment   has              [TicketAssignment.TicketId]
User (agent)     -> TicketAssignment   receives         [TicketAssignment.AgentId]
User             -> TicketAssignment   assigns          [TicketAssignment.AssignedById]
Ticket           -> TicketReply        contains         [TicketReply.TicketId]
User             -> TicketReply        writes           [TicketReply.AuthorId]
Ticket           -> Attachment         has              [Attachment.TicketId]
TicketReply      -> Attachment         includes, optional [Attachment.ReplyId]
User             -> Attachment         uploads          [Attachment.UploadedById]
User (agent)     -> TicketRating       is rated in      [TicketRating.AgentId]
User             -> Notification       receives         [Notification.RecipientId]
Ticket           -> Notification       triggers         [Notification.TicketId]
Ticket           -> TicketHistory      logs [TicketHistory.TicketId]
User             -> TicketHistory      performs [TicketHistory.ActorId]

One-to-one (1 : 0..1)
Ticket           -> TicketRating       a ticket has at most one rating [TicketRating.TicketId, unique]

Many-to-many
None directly. Tickets and agents are many-to-many over time, through TicketAssignment.
```
