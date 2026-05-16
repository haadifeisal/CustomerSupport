using CustomerSupport.Api.Models;

namespace CustomerSupport.Api.Repositories;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(string id);
    Task<Ticket> CreateAsync(Ticket ticket);
    Task<Ticket?> UpdateAsync(string id, Ticket ticket);
    Task<bool> DeleteAsync(string id);
}
