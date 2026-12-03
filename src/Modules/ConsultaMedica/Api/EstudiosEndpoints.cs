using System.Text.Json;
using Ginecologia.Modules.Autorizacion.Api;
using Ginecologia.Modules.ConsultaMedica.Application;
using Ginecologia.Modules.ConsultaMedica.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Ginecologia.Modules.ConsultaMedica.Api;

public sealed record CreateEstudioRequest(string Tipo, DateOnly FechaEstudio, JsonElement Datos);
public sealed record UpdateEstudioRequest(DateOnly FechaEstudio, JsonElement Datos);

/// <summary>
/// Estudios (ultrasonido y colposcopia) de una consulta. Todo el grupo exige el permiso
/// <c>estudios.gestionar</c> — también la lectura — porque solo Admin y la ginecóloga pueden verlos.
/// </summary>
public static class EstudiosEndpoints
{
    public const string Permission = "estudios.gestionar";

    public static IEndpointRouteBuilder MapEstudiosEndpoints(this IEndpointRouteBuilder e)
    {
        var porConsulta = e.MapGroup("/api/consultas/{consultaId:guid}/estudios").RequireAuthorization(p => p.AddRequirements(new PermissionRequirement(Permission)));
        porConsulta.MapGet("/", ListByConsulta);
        porConsulta.MapPost("/", Create);

        var estudios = e.MapGroup("/api/estudios").RequireAuthorization(p => p.AddRequirements(new PermissionRequirement(Permission)));
        estudios.MapGet("/", ListByPatient);
        estudios.MapGet("/{id:guid}", Get);
        estudios.MapPut("/{id:guid}", Update);
        estudios.MapDelete("/{id:guid}", Delete);
        return e;
    }

    private static async Task<IResult> ListByConsulta(Guid consultaId, ListEstudiosByConsultaUseCase u, CancellationToken ct)
    {
        try { return Results.Ok(await u.ExecuteAsync(consultaId, ct)); }
        catch (ConsultaNotFoundException) { return Results.NotFound(); }
    }

    private static async Task<IResult> ListByPatient(Guid? patientId, ListEstudiosByPatientUseCase u, CancellationToken ct, int page = 1, int pageSize = 20, string? categoria = null)
    {
        try { return Results.Ok(await u.ExecuteAsync(patientId ?? Guid.Empty, page, pageSize, categoria, ct)); }
        catch (ArgumentException x) { return Results.BadRequest(new { message = x.Message }); }
    }

    private static async Task<IResult> Get(Guid id, GetEstudioUseCase u, CancellationToken ct)
    {
        var estudio = await u.ExecuteAsync(id, ct);
        return estudio is null ? Results.NotFound() : Results.Ok(estudio);
    }

    private static async Task<IResult> Create(Guid consultaId, CreateEstudioRequest r, HttpContext h, CreateEstudioUseCase u, CancellationToken ct)
    {
        if (!Guid.TryParse(h.User.FindFirst("sub")?.Value, out var userId)) return Results.Unauthorized();
        try
        {
            var estudio = await u.ExecuteAsync(consultaId, r.Tipo, r.FechaEstudio, r.Datos, userId, ct);
            return Results.Created($"/api/estudios/{estudio.Id}", estudio);
        }
        catch (ConsultaNotFoundException) { return Results.NotFound(); }
        catch (ConsultaFinalizadaException x) { return Results.Conflict(new { message = x.Message }); }
        catch (ArgumentException x) { return Results.BadRequest(new { message = x.Message }); }
    }

    private static async Task<IResult> Update(Guid id, UpdateEstudioRequest r, UpdateEstudioUseCase u, CancellationToken ct)
    {
        try { return Results.Ok(await u.ExecuteAsync(id, r.FechaEstudio, r.Datos, ct)); }
        catch (KeyNotFoundException) { return Results.NotFound(); }
        catch (ConsultaFinalizadaException x) { return Results.Conflict(new { message = x.Message }); }
        catch (ArgumentException x) { return Results.BadRequest(new { message = x.Message }); }
    }

    private static async Task<IResult> Delete(Guid id, DeleteEstudioUseCase u, CancellationToken ct)
    {
        try { await u.ExecuteAsync(id, ct); return Results.NoContent(); }
        catch (KeyNotFoundException) { return Results.NotFound(); }
        catch (ConsultaFinalizadaException x) { return Results.Conflict(new { message = x.Message }); }
    }
}
