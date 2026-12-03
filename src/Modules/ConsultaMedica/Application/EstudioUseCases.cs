using System.Text.Json;
using Ginecologia.Modules.ConsultaMedica.Domain;
namespace Ginecologia.Modules.ConsultaMedica.Application;

public sealed class CreateEstudioUseCase(IConsultaRepository consultas)
{
    public async Task<EstudioDto> ExecuteAsync(Guid consultaId, string tipo, DateOnly fechaEstudio, JsonElement datos, Guid userId, CancellationToken ct = default)
    {
        var consulta = await consultas.FindByIdWithEstudiosAsync(consultaId, ct) ?? throw new ConsultaNotFoundException(consultaId);
        var estudio = consulta.AddEstudio(tipo, fechaEstudio, datos.GetRawText(), userId);
        await consultas.SaveChangesAsync(ct);
        return EstudioDto.From(consulta, estudio);
    }
}

public sealed class UpdateEstudioUseCase(IConsultaRepository consultas)
{
    public async Task<EstudioDto> ExecuteAsync(Guid estudioId, DateOnly fechaEstudio, JsonElement datos, CancellationToken ct = default)
    {
        var consulta = await consultas.FindByEstudioIdAsync(estudioId, ct) ?? throw new EstudioNotFoundException(estudioId);
        var estudio = consulta.UpdateEstudio(estudioId, fechaEstudio, datos.GetRawText());
        await consultas.SaveChangesAsync(ct);
        return EstudioDto.From(consulta, estudio);
    }
}

public sealed class DeleteEstudioUseCase(IConsultaRepository consultas)
{
    public async Task ExecuteAsync(Guid estudioId, CancellationToken ct = default)
    {
        var consulta = await consultas.FindByEstudioIdAsync(estudioId, ct) ?? throw new EstudioNotFoundException(estudioId);
        consulta.RemoveEstudio(estudioId);
        await consultas.SaveChangesAsync(ct);
    }
}

public sealed class GetEstudioUseCase(IConsultaRepository consultas)
{
    public async Task<EstudioDto?> ExecuteAsync(Guid estudioId, CancellationToken ct = default)
    {
        var consulta = await consultas.FindByEstudioIdAsync(estudioId, ct);
        var estudio = consulta?.Estudios.SingleOrDefault(x => x.Id == estudioId);
        return consulta is null || estudio is null ? null : EstudioDto.From(consulta, estudio);
    }
}

public sealed class ListEstudiosByConsultaUseCase(IConsultaRepository consultas)
{
    public async Task<IReadOnlyList<EstudioDto>> ExecuteAsync(Guid consultaId, CancellationToken ct = default)
    {
        var consulta = await consultas.FindByIdWithEstudiosAsync(consultaId, ct) ?? throw new ConsultaNotFoundException(consultaId);
        return consulta.Estudios.OrderBy(x => x.CreatedAtUtc).Select(x => EstudioDto.From(consulta, x)).ToList();
    }
}

public sealed class ListEstudiosByPatientUseCase(IConsultaRepository consultas)
{
    public Task<PagedEstudioResult> ExecuteAsync(Guid patientId, int page, int pageSize, string? categoria = null, CancellationToken ct = default)
    {
        if (patientId == Guid.Empty) throw new ArgumentException("El paciente es obligatorio.", nameof(patientId));
        if (page < 1 || pageSize < 1 || pageSize > 100) throw new ArgumentException("Paginación inválida.");
        if (!string.IsNullOrWhiteSpace(categoria) && categoria is not (EstudioTipos.CategoriaUltrasonido or EstudioTipos.CategoriaColposcopia)) throw new ArgumentException("La categoría debe ser Ultrasonido o Colposcopia.", nameof(categoria));
        return consultas.ListEstudiosByPatientAsync(patientId, page, pageSize, string.IsNullOrWhiteSpace(categoria) ? null : categoria, ct);
    }
}
