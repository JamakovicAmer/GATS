using Market.Application.Modules.Applications.Board.Commands.MoveToStage;
using Market.Application.Modules.Applications.Board.Queries.GetBoard;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Applications of the active company: the Kanban board of a job post and moving an application between stages.
/// Every member sees the board; Owner and Recruiter move the cards.
/// </summary>
[ApiController]
[Authorize(Policy = PolicyNames.CompanyMember)]
public class ApplicationsController(ISender sender) : ControllerBase
{
    /// <summary>Stages of the post in order, each with its applications (oldest first).</summary>
    [HttpGet("JobPosts/{jobPostId:int}/board")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetJobBoardQueryDto> Board(int jobPostId, CancellationToken ct)
    {
        return await sender.Send(new GetJobBoardQuery { JobPostId = jobPostId }, ct);
    }

    /// <summary>Moves an application to another stage of its post; Hired, Rejected or an archived post → 409.</summary>
    [HttpPut("Applications/{id:int}/stage")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Move(int id, MoveApplicationCommand command, CancellationToken ct)
    {
        command.ApplicationId = id;
        await sender.Send(command, ct);
    }
}
