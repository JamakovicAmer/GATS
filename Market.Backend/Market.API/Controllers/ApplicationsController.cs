using Market.Application.Modules.Applications.Decision.Commands.Decide;
using Market.Application.Modules.Applications.Board.Commands.MoveToStage;
using Market.Application.Modules.Applications.Board.Queries.GetBoard;
using Market.Application.Modules.Applications.Details.Queries.DownloadCv;
using Market.Application.Modules.Applications.Details.Queries.GetById;
using Market.Application.Modules.Applications.History.Queries.List;
using Market.Application.Modules.Applications.Notes.Commands.Add;
using Market.Application.Modules.Applications.Notes.Commands.Delete;
using Market.Application.Modules.Applications.Notes.Queries.List;
using Market.Application.Modules.Applications.Ratings.Commands.Rate;
using Market.Application.Modules.Applications.Ratings.Queries.Summary;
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

    /// <summary>One application with the applicant's data.</summary>
    [HttpGet("Applications/{id:int}")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetApplicationByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetApplicationByIdQuery { Id = id }, ct);
    }

    /// <summary>
    /// The CV as a PDF download. There is no public URL for CVs: the file is read from the private storage
    /// only after the membership and tenant checks.
    /// </summary>
    [HttpGet("Applications/{id:int}/cv")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadCv(int id, CancellationToken ct)
    {
        var cv = await sender.Send(new DownloadCvQuery { ApplicationId = id }, ct);
        Response.Headers.CacheControl = "no-store";
        return File(cv.Content, "application/pdf", cv.FileName);
    }

    /// <summary>Stage changes of an application, oldest first (who, when, from which stage to which).</summary>
    [HttpGet("Applications/{id:int}/history")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<List<ListStageHistoryQueryDto>> History(int id, CancellationToken ct)
    {
        return await sender.Send(new ListStageHistoryQuery { ApplicationId = id }, ct);
    }

    /// <summary>Internal notes of an application, newest first.</summary>
    [HttpGet("Applications/{id:int}/notes")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<List<ListApplicationNotesQueryDto>> Notes(int id, CancellationToken ct)
    {
        return await sender.Send(new ListApplicationNotesQuery { ApplicationId = id }, ct);
    }

    /// <summary>Adds a note (Owner, Recruiter); returns the id of the new note.</summary>
    [HttpPost("Applications/{id:int}/notes")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> AddNote(int id, AddApplicationNoteCommand command, CancellationToken ct)
    {
        command.ApplicationId = id;
        var noteId = await sender.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, noteId);
    }

    /// <summary>Deletes a note: the author or the Owner of the company.</summary>
    [HttpDelete("Applications/notes/{noteId:int}")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task DeleteNote(int noteId, CancellationToken ct)
    {
        await sender.Send(new DeleteApplicationNoteCommand { NoteId = noteId }, ct);
    }

    /// <summary>Average rating, number of ratings and the current member's own score.</summary>
    [HttpGet("Applications/{id:int}/ratings")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetApplicationRatingsQueryDto> Ratings(int id, CancellationToken ct)
    {
        return await sender.Send(new GetApplicationRatingsQuery { ApplicationId = id }, ct);
    }

    /// <summary>Sets or changes the current member's rating (1 to 5; Owner, Recruiter).</summary>
    [HttpPut("Applications/{id:int}/rating")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task Rate(int id, RateApplicationCommand command, CancellationToken ct)
    {
        command.ApplicationId = id;
        await sender.Send(command, ct);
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

    /// <summary>
    /// Hires the applicant (Owner or Recruiter): stage Hired and an email from the company template.
    /// The hire that fills the last open position closes the post (JobPostClosed = true).
    /// </summary>
    [HttpPost("Applications/{id:int}/hire")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(typeof(DecideApplicationCommandDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<DecideApplicationCommandDto> Hire(int id, CancellationToken ct)
    {
        return await sender.Send(new DecideApplicationCommand { ApplicationId = id, Decision = ApplicationDecision.Hire }, ct);
    }

    /// <summary>Rejects the applicant (Owner or Recruiter): stage Rejected and an email from the company template.</summary>
    [HttpPost("Applications/{id:int}/reject")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Reject(int id, CancellationToken ct)
    {
        await sender.Send(new DecideApplicationCommand { ApplicationId = id, Decision = ApplicationDecision.Reject }, ct);
    }
}
