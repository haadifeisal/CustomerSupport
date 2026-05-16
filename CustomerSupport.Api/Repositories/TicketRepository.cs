using CustomerSupport.Api.Infrastructure;
using CustomerSupport.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerSupport.Api.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public async Task<IEnumerable<Ticket>> GetAllAsync() =>
        await db.Tickets.ToListAsync();

    public async Task<Ticket?> GetByIdAsync(string id) =>
        await db.Tickets.FindAsync(id);

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket?> UpdateAsync(string id, Ticket ticket)
    {
        var existing = await db.Tickets.FindAsync(id);
        if (existing is null) return null;

        existing.Title = ticket.Title;
        existing.Description = ticket.Description;
        existing.Status = ticket.Status;
        existing.Priority = ticket.Priority;

        await db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var existing = await db.Tickets.FindAsync(id);
        if (existing is null) return false;

        db.Tickets.Remove(existing);
        await db.SaveChangesAsync();
        return true;
    }
}
