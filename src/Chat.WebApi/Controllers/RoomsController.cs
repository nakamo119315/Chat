using Chat.Application.ChatRooms.Commands.CreateRoom;
using Chat.Application.ChatRooms.Commands.DeleteRoom;
using Chat.Application.ChatRooms.Commands.JoinRoom;
using Chat.Application.ChatRooms.Commands.LeaveRoom;
using Chat.Application.ChatRooms.Commands.UpdateRoom;
using Chat.Application.ChatRooms.Queries.GetOpenRooms;
using Chat.Application.ChatRooms.Queries.GetRoomDetails;
using Chat.Application.ChatRooms.Queries.GetUserRooms;
using Chat.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RoomsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyRooms()
    {
        var rooms = await _mediator.Send(new GetUserRoomsQuery());
        return Ok(rooms);
    }

    [HttpGet("open")]
    public async Task<IActionResult> GetOpenRooms([FromQuery] int skip = 0, [FromQuery] int take = 20, [FromQuery] string? search = null)
    {
        var rooms = await _mediator.Send(new GetOpenRoomsQuery(skip, take, search));
        return Ok(rooms);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRoom(Guid id)
    {
        var room = await _mediator.Send(new GetRoomDetailsQuery(id));
        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest request)
    {
        var result = await _mediator.Send(new CreateRoomCommand(request.Name, request.RoomType, request.Description));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return CreatedAtAction(nameof(GetRoom), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateRoom(Guid id, [FromBody] UpdateRoomRequest request)
    {
        var result = await _mediator.Send(new UpdateRoomCommand(id, request.Name, request.Description));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRoom(Guid id)
    {
        var result = await _mediator.Send(new DeleteRoomCommand(id));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return NoContent();
    }

    [HttpPost("{id:guid}/join")]
    public async Task<IActionResult> JoinRoom(Guid id)
    {
        var result = await _mediator.Send(new JoinRoomCommand(id));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(new { Message = "Joined room successfully" });
    }

    [HttpPost("{id:guid}/leave")]
    public async Task<IActionResult> LeaveRoom(Guid id)
    {
        var result = await _mediator.Send(new LeaveRoomCommand(id));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(new { Message = "Left room successfully" });
    }
}

public record CreateRoomRequest(string Name, RoomType RoomType, string? Description = null);
public record UpdateRoomRequest(string Name, string? Description);
