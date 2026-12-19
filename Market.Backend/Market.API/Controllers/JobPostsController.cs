using Market.Application.Modules.Jobs.JobPosts.Commands.ChangeStatus;
using Market.Application.Modules.Jobs.JobPosts.Commands.Create;
using Market.Application.Modules.Jobs.JobPosts.Commands.Delete;
using Market.Application.Modules.Jobs.JobPosts.Commands.Update;
using Market.Application.Modules.Jobs.JobPosts.Queries.GetById;
using Market.Application.Modules.Jobs.JobPosts.Queries.List;
using Market.Application.Modules.Jobs.JobPosts.Queries.PublishingStatus;
using Market.Shared.Constants;
using Market.Shared.Dtos;

namespace Market.API.Controllers;

/// <summary>
/// Job posts of the active company. Every member can read them; Owner and Recruiter create, edit and delete.
/// (Policies on the class and on an action are combined: both must pass.)
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.CompanyMember)]
public class JobPostsController(ISender sender) : ControllerBase
{
    /// <summary>Posts with paging and filters (search, status, cityId, jobCategoryId), newest first.</summary>
    [HttpGet]
    public async Task<PageResult<ListJobPostsQueryDto>> List([FromQuery] ListJobPostsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>License usage: can the company publish now, and how many posts are published of the plan limit.</summary>
    [HttpGet("publishing-status")]
    public async Task<GetPublishingStatusQueryDto> PublishingStatus(CancellationToken ct)
    {
        return await sender.Send(new GetPublishingStatusQuery(), ct);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<GetJobPostByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetJobPostByIdQuery { Id = id }, ct);
    }

    /// <summary>Creates a draft. Unknown lookup value or currency → 404.</summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Create(CreateJobPostCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    /// <summary>Updates a draft or published post; closed or archived → 409.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Update(int id, UpdateJobPostCommand command, CancellationToken ct)
    {
        // Id from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
    }

    /// <summary>Draft → Published. Deadline passed, no valid license, plan limit reached or another status → 409.</summary>
    [HttpPost("{id:int}/publish")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Publish(int id, CancellationToken ct)
    {
        await sender.Send(new ChangeJobPostStatusCommand { Id = id, Action = JobPostStatusAction.Publish }, ct);
    }

    /// <summary>Published → Closed (no new applications). Another status → 409.</summary>
    [HttpPost("{id:int}/close")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Close(int id, CancellationToken ct)
    {
        await sender.Send(new ChangeJobPostStatusCommand { Id = id, Action = JobPostStatusAction.Close }, ct);
    }

    /// <summary>Closed → Archived. Another status → 409.</summary>
    [HttpPost("{id:int}/archive")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Archive(int id, CancellationToken ct)
    {
        await sender.Send(new ChangeJobPostStatusCommand { Id = id, Action = JobPostStatusAction.Archive }, ct);
    }

    /// <summary>Deletes a draft; any other status → 409.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.CompanyRecruiter)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorDto), StatusCodes.Status409Conflict)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteJobPostCommand { Id = id }, ct);
    }
}
