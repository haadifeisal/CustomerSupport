using CustomerSupport.Api.DataTransferObjects;
using CustomerSupport.Api.Models;
using CustomerSupport.Api.Repositories;
using CustomerSupport.Api.Services;
using Moq;

namespace CustomerSupport.Api.Tests.Services;

public class TicketServiceTests
{
    private readonly Mock<ITicketRepository> _repoMock = new();
    private readonly TicketService _service;

    public TicketServiceTests()
    {
        _service = new TicketService(_repoMock.Object);
    }

    // ── GetAllTickets ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllTickets_ReturnsAllTickets()
    {
        var tickets = new List<Ticket>
        {
            new() { Title = "First" },
            new() { Title = "Second" }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(tickets);

        var result = await _service.GetAllTickets();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllTickets_ReturnsEmpty_WhenNoTickets()
    {
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync([]);

        var result = await _service.GetAllTickets();

        Assert.Empty(result);
    }

    // ── GetTicketById ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTicketById_ReturnsTicket_WhenFound()
    {
        var ticket = new Ticket { Title = "Found ticket" };
        _repoMock.Setup(r => r.GetByIdAsync(ticket.Id)).ReturnsAsync(ticket);

        var result = await _service.GetTicketById(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.Id, result.Id);
    }

    [Fact]
    public async Task GetTicketById_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Ticket?)null);

        var result = await _service.GetTicketById(Guid.NewGuid().ToString());

        Assert.Null(result);
    }

    // ── CreateTicket ─────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateTicket_ReturnsCreatedTicket_WithOpenStatus()
    {
        var dto = new CreateTicketDto
        {
            Title = "New ticket",
            Description = "Details",
            Priority = TicketPriority.High,
            CreatedBy = "bob"
        };

        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket t) => t);

        var result = await _service.CreateTicket(dto);

        Assert.Equal("New ticket", result.Title);
        Assert.Equal(TicketStatus.Open, result.Status);
        Assert.Equal(TicketPriority.High, result.Priority);
        Assert.Equal("bob", result.CreatedBy);
    }

    [Fact]
    public async Task CreateTicket_Throws_WhenRepositoryFails()
    {
        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<Ticket>()))
            .ThrowsAsync(new Exception("DB error"));

        var dto = new CreateTicketDto { Title = "Will fail" };

        await Assert.ThrowsAsync<Exception>(() => _service.CreateTicket(dto));
    }

    // ── UpdateTicket ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateTicket_ReturnsUpdatedTicket_WhenFound()
    {
        var existing = new Ticket { Title = "Old", Status = TicketStatus.Open };
        var dto = new UpdateTicketDto
        {
            Title = "Updated",
            Description = "New desc",
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Low
        };

        _repoMock.Setup(r => r.GetByIdAsync(existing.Id)).ReturnsAsync(existing);
        _repoMock
            .Setup(r => r.UpdateAsync(existing.Id, It.IsAny<Ticket>()))
            .ReturnsAsync((string _, Ticket t) => t);

        var result = await _service.UpdateTicket(existing.Id, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.Title);
        Assert.Equal(TicketStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task UpdateTicket_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<string>())).ReturnsAsync((Ticket?)null);

        var result = await _service.UpdateTicket(Guid.NewGuid().ToString(), new UpdateTicketDto());

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateTicket_Throws_WhenRepositoryFails()
    {
        var existing = new Ticket { Title = "Exists" };
        _repoMock.Setup(r => r.GetByIdAsync(existing.Id)).ReturnsAsync(existing);
        _repoMock
            .Setup(r => r.UpdateAsync(existing.Id, It.IsAny<Ticket>()))
            .ThrowsAsync(new Exception("DB error"));

        await Assert.ThrowsAsync<Exception>(() =>
            _service.UpdateTicket(existing.Id, new UpdateTicketDto()));
    }

    // ── DeleteTicket ─────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteTicket_ReturnsTrue_WhenDeleted()
    {
        var id = Guid.NewGuid().ToString();
        _repoMock.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);

        var result = await _service.DeleteTicket(id);

        Assert.True(result);
    }

    [Fact]
    public async Task DeleteTicket_ReturnsFalse_WhenNotFound()
    {
        _repoMock.Setup(r => r.DeleteAsync(It.IsAny<string>())).ReturnsAsync(false);

        var result = await _service.DeleteTicket(Guid.NewGuid().ToString());

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTicket_Throws_WhenRepositoryFails()
    {
        _repoMock
            .Setup(r => r.DeleteAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception("DB error"));

        await Assert.ThrowsAsync<Exception>(() =>
            _service.DeleteTicket(Guid.NewGuid().ToString()));
    }
}
