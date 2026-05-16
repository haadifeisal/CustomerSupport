using CustomerSupport.Api.Models;

namespace CustomerSupport.Api.DataTransferObjects;

public class CreateTicketDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public string CreatedBy { get; set; } = string.Empty;
}
