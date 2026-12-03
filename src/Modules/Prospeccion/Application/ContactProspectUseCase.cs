namespace Ginecologia.Modules.Prospeccion.Application;

/// <summary>
/// El contacto se hace manualmente por WhatsApp (redirección al chat desde la pantalla); esto solo registra
/// que ya se le escribió al prospecto, pasándolo de Nuevo a Contactado.
/// </summary>
public sealed class ContactProspectUseCase(IProspectRepository prospects)
{
    public async Task<ProspectDto> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var prospect = await prospects.FindByIdAsync(id, cancellationToken) ?? throw new ProspectNotFoundException(id);
        prospect.MarcarContactado();
        await prospects.SaveChangesAsync(cancellationToken);
        return ProspectDto.From(prospect);
    }
}
