using System.Globalization;
using System.Text;

namespace Ginecologia.Modules.Auth.Application;

/// <summary>
/// Las tres preguntas personales de recuperación de contraseña. Son las mismas para todos los usuarios;
/// lo que cambia es la respuesta que cada uno registra al crearse la cuenta. El orden es significativo
/// (respuesta N corresponde a pregunta N) y no debe alterarse una vez que hay cuentas con respuestas.
/// </summary>
public static class RecoveryQuestions
{
    public const int Count = 3;
    private const int MinAnswerLength = 2;
    private const int MaxAnswerLength = 100;

    public static readonly IReadOnlyList<string> All =
    [
        "¿Cómo se llamaba tu primera mascota?",
        "¿En qué ciudad o pueblo naciste?",
        "¿Cuál es el nombre de tu mejor amigo o amiga de la infancia?",
    ];

    /// <summary>Minúsculas, sin tildes y con espacios colapsados: "  Mánagua " y "managua" son la misma respuesta.</summary>
    public static string Normalize(string? answer)
    {
        if (string.IsNullOrWhiteSpace(answer)) return string.Empty;
        var decomposed = answer.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        var previousWasSpace = false;
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsWhiteSpace(character))
            {
                if (!previousWasSpace) builder.Append(' ');
                previousWasSpace = true;
                continue;
            }
            builder.Append(character);
            previousWasSpace = false;
        }
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Valida y normaliza las tres respuestas; lanza ArgumentException si falta alguna o es inválida.</summary>
    public static IReadOnlyList<string> NormalizeAll(IReadOnlyList<string>? answers)
    {
        if (answers is null || answers.Count != Count)
            throw new ArgumentException($"Tenés que responder las {Count} preguntas de recuperación.");

        var normalized = new List<string>(Count);
        for (var index = 0; index < Count; index++)
        {
            var value = Normalize(answers[index]);
            if (value.Length < MinAnswerLength)
                throw new ArgumentException($"La respuesta a la pregunta {index + 1} debe tener al menos {MinAnswerLength} caracteres.");
            if (value.Length > MaxAnswerLength)
                throw new ArgumentException($"La respuesta a la pregunta {index + 1} no puede superar {MaxAnswerLength} caracteres.");
            normalized.Add(value);
        }
        return normalized;
    }
}
