using Market.Application.Modules.Auth.Common;
using Market.Domain.Entities.Companies;

namespace Market.Application.Modules.Companies.Commands.Register;

public sealed class RegisterCompanyCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    IPasswordHasher<MarketUserEntity> hasher,
    TimeProvider timeProvider)
    : IRequestHandler<RegisterCompanyCommand, RegisterCompanyCommandDto>
{
    /// <summary>The owner is the first member, so the numbering starts here.</summary>
    private static readonly string FirstEmployeeCode =
        1.ToString(new string('0', CompanyMemberEntity.Constraints.EmployeeCodeDigits));

    public async Task<RegisterCompanyCommandDto> Handle(RegisterCompanyCommand request, CancellationToken ct)
    {
        // Required fields, lengths and formats are checked by RegisterCompanyCommandValidator.
        // Rules that need the database are checked here (see ValidationBehavior).
        if (!await ctx.Industries.AnyAsync(i => i.Id == request.IndustryId, ct))
            throw new MarketNotFoundException($"Djelatnost (ID={request.IndustryId}) nije pronađena.");

        if (!await ctx.Cities.AnyAsync(c => c.Id == request.CityId, ct))
            throw new MarketNotFoundException($"Grad (ID={request.CityId}) nije pronađen.");

        // Same check as customer registration: case-insensitive, the unique index stays as the last guard.
        var email = request.Email.Trim().ToLowerInvariant();
        if (await ctx.Users.AnyAsync(u => u.Email.ToLower() == email, ct))
            throw new MarketConflictException("Email je već registrovan.");

        var name = request.CompanyName.Trim();
        var slug = await GenerateUniqueSlugAsync(name, ct);

        var owner = new MarketUserEntity
        {
            Firstname = request.Firstname.Trim(),
            Lastname = request.Lastname.Trim(),
            Email = email,
            Phone = request.Phone.TrimToNull(),
            IsAdmin = false,
            IsEnabled = true
        };
        owner.PasswordHash = hasher.HashPassword(owner, request.Password);

        var company = new CompanyEntity
        {
            Name = name,
            Slug = slug,
            IndustryId = request.IndustryId,
            EmployeeCount = request.EmployeeCount,
            CityId = request.CityId,
            Address = request.CompanyAddress.Trim(),
            Email = request.CompanyEmail.Trim().ToLowerInvariant(),
            Phone = request.CompanyPhone.TrimToNull(),
            Website = request.Website.TrimToNull(),
            IsActive = true
        };

        // Linked through navigations, so EF inserts the user and the company first and fills in both
        // foreign keys of the membership; all three rows are saved in one transaction.
        company.Members.Add(new CompanyMemberEntity
        {
            User = owner,
            EmployeeCode = FirstEmployeeCode,
            Role = CompanyRole.Owner,
            JoinedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            IsActive = true
        });

        ctx.Users.Add(owner);
        ctx.Companies.Add(company);
        await ctx.SaveChangesAsync(ct);

        // The owner is logged in right away; the access token needs the Id assigned above.
        var tokens = ctx.StartSession(jwt, owner);
        await ctx.SaveChangesAsync(ct);

        return new RegisterCompanyCommandDto
        {
            AccessToken = tokens.AccessToken,
            RefreshToken = tokens.RefreshTokenRaw,
            AccessTokenExpiresAtUtc = tokens.AccessTokenExpiresAtUtc,
            RefreshTokenExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
            CompanyId = company.Id,
            CompanySlug = company.Slug
        };
    }

    /// <summary>
    /// Slug from the name; if it is taken, the first free "-2", "-3"... variant.
    /// Deleted companies are included (IgnoreQueryFilters): their old public links must not
    /// start pointing to a new company.
    /// </summary>
    private async Task<string> GenerateUniqueSlugAsync(string name, CancellationToken ct)
    {
        var maxLength = CompanyEntity.Constraints.SlugMaxLength;
        var baseSlug = SlugGenerator.Generate(name, maxLength);

        // Shortened to leave room for a suffix, so every candidate starts with this prefix.
        var prefix = baseSlug.Length > maxLength - 8 ? baseSlug[..(maxLength - 8)] : baseSlug;

        var taken = await ctx.Companies
            .IgnoreQueryFilters()
            .Where(c => c.Slug.StartsWith(prefix))
            .Select(c => c.Slug)
            .ToListAsync(ct);

        return SlugGenerator.MakeUnique(baseSlug, taken.ToHashSet(), maxLength);
    }
}
