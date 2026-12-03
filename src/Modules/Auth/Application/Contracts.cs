using Ginecologia.Modules.Auth.Domain;

namespace Ginecologia.Modules.Auth.Application;

public interface IAuthAccountRepository
{
    Task<AuthAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<AuthAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Guid>> ListIdsWithRecoveryAnswersAsync(CancellationToken cancellationToken = default);
    Task<bool> HasAccountsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(AuthAccount account, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPasswordService
{
    string Hash(AuthAccount account, string password);
    bool Verify(AuthAccount account, string password);
    /// <summary>Hashea un texto secreto arbitrario (p. ej. una respuesta de recuperación ya normalizada).</summary>
    string HashSecret(AuthAccount account, string secret);
    bool VerifySecret(AuthAccount account, string hash, string secret);
}

public interface ITokenIssuer
{
    IssuedToken Issue(AuthAccount account);
}

/// <summary>Public in-process contract consumed by the Usuarios module; it deliberately exposes no Auth domain type.</summary>
public interface IAuthAccountManager
{
    Task<AuthAccountSummary> CreateAsync(CreateAuthAccountRequest request, CancellationToken cancellationToken = default);
    Task ChangeRoleAsync(Guid accountId, string role, CancellationToken cancellationToken = default);
    Task DeactivateAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task ActivateAsync(Guid accountId, CancellationToken cancellationToken = default);
    /// <summary>El administrador fija una contraseña nueva sin conocer la anterior.</summary>
    Task SetPasswordAsync(Guid accountId, string newPassword, CancellationToken cancellationToken = default);
    /// <summary>El administrador reemplaza las tres respuestas de recuperación (en el orden de las preguntas fijas).</summary>
    Task SetRecoveryAnswersAsync(Guid accountId, IReadOnlyList<string> answers, CancellationToken cancellationToken = default);
    /// <summary>Ids de las cuentas que ya tienen las tres respuestas de recuperación configuradas.</summary>
    Task<IReadOnlySet<Guid>> ListAccountIdsWithRecoveryAsync(CancellationToken cancellationToken = default);
}

public sealed record CreateAuthAccountRequest(string Email, string Password, string Role, IReadOnlyList<string> RecoveryAnswers);
public sealed record AuthAccountSummary(Guid Id, string Email, string Role);

public sealed class AuthAccountConflictException(string email)
    : InvalidOperationException($"Ya existe una cuenta para {email}.");

public sealed class InvalidCurrentPasswordException()
    : InvalidOperationException("La contraseña actual no es correcta.");

public sealed class InvalidRecoveryException()
    : InvalidOperationException("No pudimos verificar tus datos. Revisá el correo y las respuestas, o pedile al administrador que restablezca tu contraseña.");

public sealed record PublicAuthUser(Guid Id, string Email, string Role, IReadOnlyList<string> Permisos);

public sealed record IssuedToken(string AccessToken, DateTime ExpiresAtUtc);
public sealed record LoginResult(string AccessToken, DateTime ExpiresAtUtc, PublicAuthUser User);
