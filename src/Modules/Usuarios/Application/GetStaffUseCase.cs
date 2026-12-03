using Ginecologia.Modules.Auth.Application;

namespace Ginecologia.Modules.Usuarios.Application;

public sealed class GetStaffUseCase(IStaffProfileRepository profiles, IAuthAccountManager accounts)
{
    public async Task<StaffDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var profile = await profiles.FindByIdAsync(id, cancellationToken);
        if (profile is null) return null;
        var configured = await accounts.ListAccountIdsWithRecoveryAsync(cancellationToken);
        return StaffDto.From(profile, configured.Contains(profile.Id));
    }
}
