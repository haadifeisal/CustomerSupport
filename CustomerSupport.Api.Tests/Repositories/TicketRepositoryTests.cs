using CustomerSupport.Api.Infrastructure;
using CustomerSupport.Api.Models;
using CustomerSupport.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CustomerSupport.Api.Tests.Repositories;

public class TicketRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly TicketRepository _repository;

    public TicketRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _repository = new TicketRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    // ── GetAllAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsAllTickets()
    {
        _db.Tickets.AddRange(
            new Ticket { Title = "A" },
            new Ticket { Title = "B" }
        );
        await _db.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenNoTickets()
    {
        var result = await _repository.GetAllAsync();

        Assert.Empty(result);
    }

    // ── GetByIdAsync ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ReturnsTicket_WhenExists()
    {
        var ticket = new Ticket { Title = "Test ticket" };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.Id, result.Id);
        Assert.Equal("Test ticket", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid().ToString());

        Assert.Null(result);
    }

    // ── CreateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_PersistsAndReturnsTicket()
    {
        var ticket = new Ticket
        {
            Title = "New ticket",
            Description = "Details",
            Priority = TicketPriority.High,
            CreatedBy = "alice"
        };

        var result = await _repository.CreateAsync(ticket);

        Assert.NotNull(result);
        Assert.Equal("New ticket", result.Title);
        Assert.Equal(1, await _db.Tickets.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_AssignsId()
    {
        var ticket = new Ticket { Title = "Has ID" };
        var result = await _repository.CreateAsync(ticket);

        Assert.False(string.IsNullOrEmpty(result.Id));
    }

    // ── UpdateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_UpdatesAndReturnsTicket_WhenExists()
    {
        var ticket = new Ticket { Title = "Original", Status = TicketStatus.Open };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        var updated = new Ticket
        {
            Title = "Updated",
            Description = "New desc",
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Low
        };

        var result = await _repository.UpdateAsync(ticket.Id, updated);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.Title);
        Assert.Equal(TicketStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _repository.UpdateAsync(Guid.NewGuid().ToString(), new Ticket());

        Assert.Null(result);
    }

    // ── DeleteAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ReturnsTrueAndRemovesTicket_WhenExists()
    {
        var ticket = new Ticket { Title = "To delete" };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        var result = await _repository.DeleteAsync(ticket.Id);

        Assert.True(result);
        Assert.Equal(0, await _db.Tickets.CountAsync());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _repository.DeleteAsync(Guid.NewGuid().ToString());

        Assert.False(result);
    }
}
