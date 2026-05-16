using CustomerSupport.Api.Models;

namespace CustomerSupport.Api.DataTransferObjects;

public class UpdateTicketDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
}
