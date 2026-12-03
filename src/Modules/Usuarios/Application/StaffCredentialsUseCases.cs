using Ginecologia.Modules.Auth.Application;

namespace Ginecologia.Modules.Usuarios.Application;

/// <summary>El administrador fija una contraseña nueva para un usuario existente.</summary>
public sealed class ResetStaffPasswordUseCase(IAuthAccountManager accounts, IStaffProfileRepository profiles)
{
    public async Task ExecuteAsync(Guid id, string newPassword, CancellationToken cancellationToken = default)
    {
        _ = await profiles.FindByIdAsync(id, cancellationToken) ?? throw new StaffNotFoundException(id);
        await accounts.SetPasswordAsync(id, newPassword, cancellationToken);
    }
}

/// <summary>El administrador actualiza las respuestas de las tres preguntas de recuperación de un usuario.</summary>
public sealed class SetStaffRecoveryAnswersUseCase(IAuthAccountManager accounts, IStaffProfileRepository profiles)
{
    public async Task ExecuteAsync(Guid id, IReadOnlyList<string> answers, CancellationToken cancellationToken = default)
    {
        _ = await profiles.FindByIdAsync(id, cancellationToken) ?? throw new StaffNotFoundException(id);
        await accounts.SetRecoveryAnswersAsync(id, answers, cancellationToken);
    }
}
