using Market.Application.Modules.Auth.Commands.Login;
using Market.Application.Modules.Auth.Common;

namespace Market.Application.Modules.Companies.Commands.Switch;

public sealed class SwitchCompanyCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IJwtTokenService jwt,
    TimeProvider timeProvider)
    : IRequestHandler<SwitchCompanyCommand, LoginCommandDto>
{
    public async Task<LoginCommandDto> Handle(SwitchCompanyCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // 404 instead of 403: a user must not learn which company Ids exist
        // Another company than the active one, so the tenant filter is switched off
        var isMember = await ctx.CompanyMembers.IgnoreQueryFilters([QueryFilters.Tenant]).AnyAsync(
            m => m.CompanyId == request.CompanyId && m.UserId == userId && m.IsActive && m.Company!.IsActive, ct);
        if (!isMember)
            throw new MarketNotFoundException("Firma nije pronađena među vašim firmama.");

        var user = await ctx.Users.FirstAsync(u => u.Id == userId, ct);

        // The old session of this client ends; a token of another user is simply ignored
        var oldHash = jwt.HashRefreshToken(request.RefreshToken);
        var oldToken = await ctx.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == oldHash && t.UserId == userId && !t.IsRevoked, ct);
        if (oldToken is not null)
        {
            oldToken.IsRevoked = true;
            oldToken.RevokedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        }

        // StartSessionAsync keeps the remembered company when the user is still its member
        user.ActiveCompanyId = request.CompanyId;
        var tokens = await ctx.StartSessionAsync(jwt, user, ct, oldToken?.Fingerprint);
        await ctx.SaveChangesAsync(ct);

        return new LoginCommandDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshTokenRaw,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            RefreshTokenExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc
        };
    }
}
