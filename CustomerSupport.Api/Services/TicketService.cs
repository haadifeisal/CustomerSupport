using CustomerSupport.Api.Models;
using CustomerSupport.Api.DataTransferObjects;
using CustomerSupport.Api.Repositories;
using Serilog;

namespace CustomerSupport.Api.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;
    private readonly Serilog.ILogger _logger = Log.ForContext<TicketService>();

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Ticket>> GetAllTickets()
    {
        var tickets = await _repository.GetAllAsync();
        _logger.Information("Retrieved {Count} tickets", tickets.Count());
        return tickets;
    }

    public async Task<Ticket?> GetTicketById(string id)
    {
        _logger.Information("Fetching ticket {TicketId}", id);
        var ticket = await _repository.GetByIdAsync(id);

        if (ticket is null)
            _logger.Warning("Ticket {TicketId} not found", id);
        else
            _logger.Information("Ticket {TicketId} found with status {Status}", id, ticket.Status);

        return ticket;
    }

    public async Task<Ticket> CreateTicket(CreateTicketDto dto)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            CreatedBy = dto.CreatedBy,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            var created = await _repository.CreateAsync(ticket);
            _logger.Information("Ticket {TicketId} created successfully", created.Id);
            return created;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to create ticket with title {Title}", dto.Title);
            throw;
        }
    }

    public async Task<Ticket?> UpdateTicket(string id, UpdateTicketDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.Warning("Update failed — ticket {TicketId} not found", id);
            return null;
        }

        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.Status = dto.Status;
        existing.Priority = dto.Priority;

        try
        {
            var updated = await _repository.UpdateAsync(id, existing);
            _logger.Information("Ticket {TicketId} updated successfully", id);
            return updated;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to update ticket {TicketId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteTicket(string id)
    {
        try
        {
            var deleted = await _repository.DeleteAsync(id);

            if (deleted)
                _logger.Information("Ticket {TicketId} deleted successfully", id);
            else
                _logger.Warning("Delete failed — ticket {TicketId} not found", id);

            return deleted;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Failed to delete ticket {TicketId}", id);
            throw;
        }
    }
}
