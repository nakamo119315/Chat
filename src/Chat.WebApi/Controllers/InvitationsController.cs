using Chat.Application.Invitations.Commands.AcceptInvitation;
using Chat.Application.Invitations.Commands.CreateInvitation;
using Chat.Application.Invitations.Commands.RejectInvitation;
using Chat.Application.Invitations.Queries.GetUserInvitations;
using Chat.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InvitationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public InvitationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyInvitations([FromQuery] InvitationStatus? status = null)
    {
        var invitations = await _mediator.Send(new GetUserInvitationsQuery(status));
        return Ok(invitations);
    }

    [HttpPost]
    public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationRequest request)
    {
        var result = await _mediator.Send(new CreateInvitationCommand(request.RoomId, request.InvitedUserId, request.ValidForHours));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(result.Data);
    }

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> AcceptInvitation(Guid id)
    {
        var result = await _mediator.Send(new AcceptInvitationCommand(InvitationId: id));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(new { Message = "Invitation accepted" });
    }

    [HttpPost("accept-by-token")]
    public async Task<IActionResult> AcceptInvitationByToken([FromBody] AcceptByTokenRequest request)
    {
        var result = await _mediator.Send(new AcceptInvitationCommand(Token: request.Token));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(new { Message = "Invitation accepted" });
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> RejectInvitation(Guid id)
    {
        var result = await _mediator.Send(new RejectInvitationCommand(id));

        if (!result.Succeeded)
        {
            return BadRequest(new { Errors = result.Errors });
        }

        return Ok(new { Message = "Invitation rejected" });
    }
}

public record CreateInvitationRequest(Guid RoomId, Guid? InvitedUserId = null, int? ValidForHours = null);
public record AcceptByTokenRequest(string Token);
