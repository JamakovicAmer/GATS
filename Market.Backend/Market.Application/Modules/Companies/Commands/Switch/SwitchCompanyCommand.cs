using Market.Application.Modules.Auth.Commands.Login;

namespace Market.Application.Modules.Companies.Commands.Switch;

/// <summary>
/// Makes another company the active one and issues new tokens for it (same response as login).
/// </summary>
public sealed class SwitchCompanyCommand : IRequest<LoginCommandDto>
{
    public int CompanyId { get; init; }

    /// <summary>
    /// The client's current refresh token. It is revoked, because the client replaces it with the new one.
    /// </summary>
    public string RefreshToken { get; init; } = string.Empty;
}
