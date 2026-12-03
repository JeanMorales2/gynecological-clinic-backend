using Ginecologia.Modules.Auth.Application;

namespace Ginecologia.Modules.Usuarios.Application;

public sealed class ListStaffUseCase(IStaffProfileRepository profiles, IAuthAccountManager accounts)
{
    public async Task<IReadOnlyList<StaffDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var configured = await accounts.ListAccountIdsWithRecoveryAsync(cancellationToken);
        return (await profiles.ListAsync(cancellationToken)).Select(profile => StaffDto.From(profile, configured.Contains(profile.Id))).ToArray();
    }
}
