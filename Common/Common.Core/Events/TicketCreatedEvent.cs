namespace Common.Core.Events;

public class TicketCreatedEvent() : BaseEvent(nameof(TicketCreatedEvent))
{
    public required string Username { get; set; }
    public string? TypeError { get; set; }
    public required string DetailError { get; set; }
    
}