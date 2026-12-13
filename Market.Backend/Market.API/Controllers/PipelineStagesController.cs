using Market.Application.Modules.Jobs.PipelineStages.Commands.Add;
using Market.Application.Modules.Jobs.PipelineStages.Commands.Delete;
using Market.Application.Modules.Jobs.PipelineStages.Commands.Rename;
using Market.Application.Modules.Jobs.PipelineStages.Commands.Reorder;
using Market.Application.Modules.Jobs.PipelineStages.Queries.List;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Pipeline stages of a job post. Every member can read them; Owner and Recruiter add, rename, delete and reorder
/// custom stages. The system stages (Applied, Hired, Rejected) cannot be changed.
/// </summary>
[ApiController]
[Route("JobPosts/{jobPostId:int}/stages")]
[Authorize(Policy = PolicyNames.CompanyMember)]
public class PipelineStagesController(ISender sender) : ControllerBase
{
    /// <summary>Stages in board order.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<List<ListPipelineStagesQueryDto>> List(int jobPostId, CancellationToken ct)
    {
        return await sender.Send(new ListPipelineStagesQuery { JobPostId = jobPostId }, ct);
    }

    /// <summary>Adds a custom stage before Hired; duplicate name or too many stages → 409.</summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Add(int jobPostId, AddPipelineStageCommand command, CancellationToken ct)
    {
        command.JobPostId = jobPostId;
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(List), new { jobPostId }, new { id });
    }

    /// <summary>Renames a custom stage; system stage or duplicate name → 409.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Rename(int jobPostId, int id, RenamePipelineStageCommand command, CancellationToken ct)
    {
        command.JobPostId = jobPostId;
        command.Id = id;
        await sender.Send(command, ct);
    }

    /// <summary>New order of the custom stages (all of them, each once); an outdated list → 409.</summary>
    [HttpPut("order")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Reorder(int jobPostId, ReorderPipelineStagesCommand command, CancellationToken ct)
    {
        command.JobPostId = jobPostId;
        await sender.Send(command, ct);
    }

    /// <summary>Deletes a custom stage; system stage → 409.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Delete(int jobPostId, int id, CancellationToken ct)
    {
        await sender.Send(new DeletePipelineStageCommand { JobPostId = jobPostId, Id = id }, ct);
    }
}
