using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Src.Application.Features.SikhEvent.Commands;
using Src.Application.Features.SikhEvent.Queries;
using Src.Application.Interfaces.Common;
using Src.Domain.Entities;
using Src.Domain.SikhEvent;
using Src.Dto.SikhEvent;

namespace Src.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SikhEventController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public SikhEventController(IMapper mapper, IMediator mediator, ICurrentUser currentUser)
    {
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
    }

    [HttpGet("Article/{SubmissionId}")]
    [Authorize(Roles = "User,Guest,Publisher,Admin")]
    public async Task<ActionResult<GetSikhEventResponseDto>> GetSikhEvent([FromRoute]int SubmissionId, CancellationToken cancellationToken)
    {
        var request = _mapper.Map<GetSikhEventQuery>((_currentUser.UserName,SubmissionId));
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpGet("Articles")]
    [Authorize(Roles = "User,Guest,Publisher,Admin")]
    public async Task<ActionResult<IEnumerable<GetSikhEventResponseDto>>> GetSikhEventPagination([FromQuery] GetSikhEventsPaginationRequestDto requestDto, CancellationToken cancellationToken)
    {
        var request = _mapper.Map<GetSikhEventPaginationQuery>((_currentUser.UserName, requestDto));
        var response = await _mediator.Send(request);
        return Ok(response);
    }

    [HttpPost("Article")]
    [Authorize(Roles = "Publisher,Admin")]
    public async Task<ActionResult<bool>> CreateSikhEvent([FromForm] CreateSikhEventRequestDto requestDto, CancellationToken cancellationToken)
    {
        var request = _mapper.Map<CreateSikhEventCommand>((_currentUser.UserName, requestDto));
        var response = await _mediator.Send(request);
        return response == true ? Ok(response) : Conflict("A Sikh event already exists for this submission");
    }

    [HttpPatch("UpdateEvent")]
    [Authorize(Roles = "Publisher,Admin")]
    public async Task<ActionResult<bool>> UpdateSikhEvent([FromForm] UpdateSikhEventRequestDto requestDto, CancellationToken cancellationToken)
    {
        var request = _mapper.Map<UpdateSikhEventCommand>((_currentUser.UserName, requestDto));
        var response = await _mediator.Send(request);
        return Ok(response);
    }
}

