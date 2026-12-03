using Ginecologia.Modules.Auth.Domain;
using Ginecologia.Modules.Autorizacion.Application;

namespace Ginecologia.Modules.Auth.Application;

public sealed class AuthAccountManager(IAuthAccountRepository accounts, IPasswordService passwords, RoleExistsUseCase roleExists) : IAuthAccountManager
{
    public async Task<AuthAccountSummary> CreateAsync(CreateAuthAccountRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("La contraseña inicial es obligatoria.", nameof(request));
        if (!await roleExists.ExecuteAsync(request.Role, cancellationToken))
            throw new ArgumentException("El rol no es válido.", nameof(request));

        var recoveryAnswers = RecoveryQuestions.NormalizeAll(request.RecoveryAnswers);
        var email = AuthAccount.NormalizeEmail(request.Email);
        if (await accounts.FindByEmailAsync(email, cancellationToken) is not null)
            throw new AuthAccountConflictException(email);

        var unhashedAccount = AuthAccount.Create(email, "pending", request.Role);
        var account = AuthAccount.Create(email, passwords.Hash(unhashedAccount, request.Password), request.Role);
        ApplyRecoveryAnswers(account, recoveryAnswers);
        await accounts.AddAsync(account, cancellationToken);
        await accounts.SaveChangesAsync(cancellationToken);
        return new AuthAccountSummary(account.Id, account.Email, account.Role);
    }

    public async Task ChangeRoleAsync(Guid accountId, string role, CancellationToken cancellationToken = default)
    {
        if (!await roleExists.ExecuteAsync(role, cancellationToken)) throw new ArgumentException("El rol no es válido.", nameof(role));
        var account = await accounts.FindByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("No existe la cuenta de autenticación.");
        account.ChangeRole(role);
        await accounts.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        var account = await accounts.FindByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("No existe la cuenta de autenticación.");
        account.Deactivate();
        await accounts.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        var account = await accounts.FindByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("No existe la cuenta de autenticación.");
        account.Activate();
        await accounts.SaveChangesAsync(cancellationToken);
    }

    public async Task SetPasswordAsync(Guid accountId, string newPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < MinPasswordLength)
            throw new ArgumentException($"La nueva contraseña debe tener al menos {MinPasswordLength} caracteres.", nameof(newPassword));
        var account = await accounts.FindByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("No existe la cuenta de autenticación.");
        account.SetPasswordHash(passwords.Hash(account, newPassword));
        account.ClearRecoveryFailures();
        await accounts.SaveChangesAsync(cancellationToken);
    }

    public async Task SetRecoveryAnswersAsync(Guid accountId, IReadOnlyList<string> answers, CancellationToken cancellationToken = default)
    {
        var normalized = RecoveryQuestions.NormalizeAll(answers);
        var account = await accounts.FindByIdAsync(accountId, cancellationToken)
            ?? throw new KeyNotFoundException("No existe la cuenta de autenticación.");
        ApplyRecoveryAnswers(account, normalized);
        await accounts.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlySet<Guid>> ListAccountIdsWithRecoveryAsync(CancellationToken cancellationToken = default) =>
        (await accounts.ListIdsWithRecoveryAnswersAsync(cancellationToken)).ToHashSet();

    private const int MinPasswordLength = 8;

    private void ApplyRecoveryAnswers(AuthAccount account, IReadOnlyList<string> normalizedAnswers) =>
        account.SetRecoveryAnswers(
            passwords.HashSecret(account, normalizedAnswers[0]),
            passwords.HashSecret(account, normalizedAnswers[1]),
            passwords.HashSecret(account, normalizedAnswers[2]));
}
