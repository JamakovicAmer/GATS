namespace Market.Application.Modules.Applications.Public.Commands.Submit;

/// <summary>What the candidate sees after applying. No Ids: the candidate has no account to use them with.</summary>
public sealed class SubmitApplicationCommandDto
{
    public required string JobTitle { get; init; }
    public required string CompanyName { get; init; }
    public required DateTime AppliedAtUtc { get; init; }
}
