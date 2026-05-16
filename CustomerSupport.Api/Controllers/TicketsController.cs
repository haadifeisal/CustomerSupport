using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using CustomerSupport.Api.DataTransferObjects;
using CustomerSupport.Api.Services;

namespace CustomerSupport.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IMapper _mapper;

    public TicketsController(ITicketService ticketService, IMapper mapper)
    {
        _ticketService = ticketService;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TicketDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketService.GetAllTickets();
        return Ok(_mapper.Map<IEnumerable<TicketDto>>(tickets));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var ticket = await _ticketService.GetTicketById(id);
        return ticket is null ? NotFound() : Ok(_mapper.Map<TicketDto>(ticket));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
    {
        var ticket = await _ticketService.CreateTicket(dto);
        var result = _mapper.Map<TicketDto>(ticket);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTicketDto dto)
    {
        var ticket = await _ticketService.UpdateTicket(id, dto);
        return ticket is null ? NotFound() : Ok(_mapper.Map<TicketDto>(ticket));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _ticketService.DeleteTicket(id);
        return deleted ? NoContent() : NotFound();
    }
}
