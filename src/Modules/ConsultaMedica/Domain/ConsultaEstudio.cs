using System.Text;
using System.Text.Json;

namespace Ginecologia.Modules.ConsultaMedica.Domain;

/// <summary>Tipos de estudio que se pueden registrar dentro de una consulta (mismos ids que usa el frontend).</summary>
public static class EstudioTipos
{
    public const string Colposcopia = "colposcopia";
    public const string CategoriaUltrasonido = "Ultrasonido";
    public const string CategoriaColposcopia = "Colposcopia";

    public static readonly IReadOnlySet<string> Ultrasonidos = new HashSet<string>
    {
        "usg-pelvico",
        "usg-obstetrico-temprano",
        "usg-obstetrico",
        "us-primer-trimestre",
        "estructural-segundo-trimestre",
        "usg-gemelar",
    };

    public static bool EsValido(string? tipo) => tipo is not null && (tipo == Colposcopia || Ultrasonidos.Contains(tipo));

    public static string CategoriaDe(string tipo) => tipo == Colposcopia ? CategoriaColposcopia : CategoriaUltrasonido;
}

/// <summary>
/// Informe de ultrasonido o colposcopia llenado durante una consulta. El contenido clínico de cada
/// plantilla (decenas de campos distintos según el tipo) se guarda como un objeto JSON opaco para el
/// backend; el frontend es quien conoce su forma y lo convierte en PDF.
/// </summary>
public sealed class ConsultaEstudio
{
    public const int MaxDatosBytes = 256 * 1024;

    private ConsultaEstudio() { }

    private ConsultaEstudio(Guid consultaId, string tipo, DateOnly fechaEstudio, string datosJson, Guid realizadoPorId)
    {
        if (consultaId == Guid.Empty) throw new ArgumentException("La consulta es obligatoria.", nameof(consultaId));
        if (realizadoPorId == Guid.Empty) throw new ArgumentException("El usuario es obligatorio.", nameof(realizadoPorId));
        if (!EstudioTipos.EsValido(tipo)) throw new ArgumentException("El tipo de estudio no es válido.", nameof(tipo));
        Id = Guid.NewGuid();
        ConsultaId = consultaId;
        Tipo = tipo;
        FechaEstudio = fechaEstudio;
        DatosJson = ValidarDatos(datosJson);
        RealizadoPorId = realizadoPorId;
        CreatedAtUtc = UpdatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid ConsultaId { get; private set; }
    public string Tipo { get; private set; } = string.Empty;
    public DateOnly FechaEstudio { get; private set; }
    public string DatosJson { get; private set; } = "{}";
    public Guid RealizadoPorId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public string Categoria => EstudioTipos.CategoriaDe(Tipo);

    public static ConsultaEstudio Create(Guid consultaId, string tipo, DateOnly fechaEstudio, string datosJson, Guid realizadoPorId) =>
        new(consultaId, tipo, fechaEstudio, datosJson, realizadoPorId);

    /// <summary>El tipo no cambia una vez creado: para otro tipo de estudio se crea uno nuevo.</summary>
    public void Actualizar(DateOnly fechaEstudio, string datosJson)
    {
        FechaEstudio = fechaEstudio;
        DatosJson = ValidarDatos(datosJson);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidarDatos(string? datosJson)
    {
        if (string.IsNullOrWhiteSpace(datosJson)) throw new ArgumentException("El contenido del estudio es obligatorio.", nameof(datosJson));
        if (Encoding.UTF8.GetByteCount(datosJson) > MaxDatosBytes) throw new ArgumentException("El contenido del estudio es demasiado grande.", nameof(datosJson));
        try
        {
            using var document = JsonDocument.Parse(datosJson);
            if (document.RootElement.ValueKind != JsonValueKind.Object) throw new ArgumentException("El contenido del estudio debe ser un objeto.", nameof(datosJson));
        }
        catch (JsonException)
        {
            throw new ArgumentException("El contenido del estudio no es un JSON válido.", nameof(datosJson));
        }
        return datosJson;
    }
}
