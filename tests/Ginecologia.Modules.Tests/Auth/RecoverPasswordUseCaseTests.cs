using Ginecologia.Modules.Auth.Application;
using Ginecologia.Modules.Auth.Domain;
using Xunit;

namespace Ginecologia.Modules.Tests.Auth;

public class RecoverPasswordUseCaseTests
{
    private static readonly string[] Respuestas = ["Firulais", "Managua", "Carlos Pérez"];

    private static (RecoverPasswordUseCase UseCase, FakeAuthAccountRepository Accounts, AuthAccount Account, FakePasswordService Passwords) CrearEscenario(bool conRespuestas = true)
    {
        var passwords = new FakePasswordService();
        var accounts = new FakeAuthAccountRepository();
        var account = AuthAccount.Create("doctora@clinica.com", "hash-inicial", AuthRoles.Ginecologa);
        if (conRespuestas)
        {
            var normalizadas = RecoveryQuestions.NormalizeAll(Respuestas);
            account.SetRecoveryAnswers(passwords.HashSecret(account, normalizadas[0]), passwords.HashSecret(account, normalizadas[1]), passwords.HashSecret(account, normalizadas[2]));
        }
        accounts.Seed(account);
        return (new RecoverPasswordUseCase(accounts, passwords), accounts, account, passwords);
    }

    [Fact]
    public async Task ConRespuestasCorrectas_CambiaLaContrasena()
    {
        var (useCase, _, account, _) = CrearEscenario();

        await useCase.ExecuteAsync(account.Email, Respuestas, "ClaveNueva123!");

        Assert.Equal("hash:ClaveNueva123!", account.PasswordHash);
    }

    [Fact]
    public async Task LasRespuestasIgnoranMayusculasTildesYEspacios()
    {
        var (useCase, _, account, _) = CrearEscenario();

        await useCase.ExecuteAsync(account.Email, ["  FIRULAIS ", "managuá", "carlos   perez"], "ClaveNueva123!");

        Assert.Equal("hash:ClaveNueva123!", account.PasswordHash);
    }

    [Fact]
    public async Task ConUnaRespuestaIncorrecta_LanzaYNoCambiaLaContrasena()
    {
        var (useCase, _, account, _) = CrearEscenario();

        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, ["Firulais", "Leon", "Carlos Pérez"], "ClaveNueva123!"));

        Assert.Equal("hash-inicial", account.PasswordHash);
    }

    [Fact]
    public async Task ConEmailInexistente_LanzaElMismoError()
    {
        var (useCase, _, _, _) = CrearEscenario();

        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync("no-existe@clinica.com", Respuestas, "ClaveNueva123!"));
    }

    [Fact]
    public async Task ConCuentaSinRespuestasConfiguradas_Lanza()
    {
        var (useCase, _, account, _) = CrearEscenario(conRespuestas: false);

        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, Respuestas, "ClaveNueva123!"));
    }

    [Fact]
    public async Task ConCuentaInactiva_Lanza()
    {
        var (useCase, _, account, _) = CrearEscenario();
        account.Deactivate();

        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, Respuestas, "ClaveNueva123!"));
    }

    [Fact]
    public async Task TrasCincoIntentosFallidos_BloqueaAunConRespuestasCorrectas()
    {
        var (useCase, _, account, _) = CrearEscenario();
        for (var i = 0; i < AuthAccount.MaxRecoveryAttempts; i++)
            await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, ["x1", "x2", "x3"], "ClaveNueva123!"));

        Assert.True(account.IsRecoveryLocked(DateTime.UtcNow));
        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, Respuestas, "ClaveNueva123!"));
        Assert.Equal("hash-inicial", account.PasswordHash);
    }

    [Fact]
    public async Task UnaRecuperacionExitosaReiniciaElContadorDeFallos()
    {
        var (useCase, _, account, _) = CrearEscenario();
        await Assert.ThrowsAsync<InvalidRecoveryException>(() => useCase.ExecuteAsync(account.Email, ["x1", "x2", "x3"], "ClaveNueva123!"));
        Assert.Equal(1, account.RecoveryFailedAttempts);

        await useCase.ExecuteAsync(account.Email, Respuestas, "ClaveNueva123!");

        Assert.Equal(0, account.RecoveryFailedAttempts);
    }

    [Theory]
    [InlineData("corta")]
    [InlineData("")]
    public async Task ConContrasenaNuevaMuyCorta_Lanza(string nuevaPassword)
    {
        var (useCase, _, account, _) = CrearEscenario();

        await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(account.Email, Respuestas, nuevaPassword));
    }

    [Fact]
    public void NormalizeAll_ConRespuestaVaciaOCantidadIncorrecta_Lanza()
    {
        Assert.Throws<ArgumentException>(() => RecoveryQuestions.NormalizeAll(["uno", "dos"]));
        Assert.Throws<ArgumentException>(() => RecoveryQuestions.NormalizeAll(["uno", " ", "tres"]));
    }
}
