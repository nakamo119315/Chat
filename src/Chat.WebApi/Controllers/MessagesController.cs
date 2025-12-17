using Chat.Application.Messages.Commands.DeleteMessage;
using Chat.Application.Messages.Commands.EditMessage;
using Chat.Application.Messages.Commands.SendMessage;
using Chat.Application.Messages.Queries.GetRoomMessages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/rooms/{roomId:guid}/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MessagesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetMessages(Guid roomId, [FromQuery] int skip = 0, [FromQuery] int take = 50)
    {
        var messages = await _mediator.Send(new GetRoomMessagesQuery(roomId, skip, take));
        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(Guid roomId, [FromBody] SendMessageRequest request)
    {
        var result = await _mediator.Send(new SendMessageCommand(roomId, request.Content));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(result.Data);
    }

    [HttpPut("{messageId:guid}")]
    public async Task<IActionResult> EditMessage(Guid roomId, Guid messageId, [FromBody] EditMessageRequest request)
    {
        var result = await _mediator.Send(new EditMessageCommand(messageId, request.Content));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(result.Data);
    }

    [HttpDelete("{messageId:guid}")]
    public async Task<IActionResult> DeleteMessage(Guid roomId, Guid messageId)
    {
        var result = await _mediator.Send(new DeleteMessageCommand(messageId));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return NoContent();
    }
}

public record SendMessageRequest(string Content);
public record EditMessageRequest(string Content);
