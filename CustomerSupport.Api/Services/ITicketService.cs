using CustomerSupport.Api.Models;
using CustomerSupport.Api.DataTransferObjects;

namespace CustomerSupport.Api.Services;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllTickets();
    Task<Ticket?> GetTicketById(string id);
    Task<Ticket> CreateTicket(CreateTicketDto dto);
    Task<Ticket?> UpdateTicket(string id, UpdateTicketDto dto);
    Task<bool> DeleteTicket(string id);
}
