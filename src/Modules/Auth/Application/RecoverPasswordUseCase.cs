using Ginecologia.Modules.Auth.Domain;

namespace Ginecologia.Modules.Auth.Application;

/// <summary>
/// Recuperación de contraseña sin correo: el usuario indica su correo, responde las tres preguntas fijas y elige
/// una contraseña nueva. Cualquier fallo (cuenta inexistente, inactiva, sin respuestas, bloqueada o respuesta
/// incorrecta) produce el mismo error para no revelar si el correo está registrado.
/// </summary>
public sealed class RecoverPasswordUseCase(IAuthAccountRepository accounts, IPasswordService passwords)
{
    private const int MinPasswordLength = 8;

    public async Task ExecuteAsync(string email, IReadOnlyList<string> answers, string newPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < MinPasswordLength)
            throw new ArgumentException($"La nueva contraseña debe tener al menos {MinPasswordLength} caracteres.", nameof(newPassword));
        if (answers is null || answers.Count != RecoveryQuestions.Count || answers.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException($"Tenés que responder las {RecoveryQuestions.Count} preguntas de recuperación.", nameof(answers));

        AuthAccount? account;
        try { account = await accounts.FindByEmailAsync(email, cancellationToken); }
        catch (ArgumentException) { throw new InvalidRecoveryException(); }

        var now = DateTime.UtcNow;
        if (account is null || !account.IsActive || !account.HasRecoveryAnswers || account.IsRecoveryLocked(now))
            throw new InvalidRecoveryException();

        var hashes = account.RecoveryAnswerHashes;
        var allCorrect = true;
        for (var index = 0; index < RecoveryQuestions.Count; index++)
            allCorrect &= passwords.VerifySecret(account, hashes[index]!, RecoveryQuestions.Normalize(answers[index]));

        if (!allCorrect)
        {
            account.RegisterRecoveryFailure(now);
            await accounts.SaveChangesAsync(cancellationToken);
            throw new InvalidRecoveryException();
        }

        account.SetPasswordHash(passwords.Hash(account, newPassword));
        account.ClearRecoveryFailures();
        await accounts.SaveChangesAsync(cancellationToken);
    }
}
