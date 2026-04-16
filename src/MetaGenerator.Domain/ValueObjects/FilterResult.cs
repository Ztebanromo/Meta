namespace MetaGenerator.Domain.ValueObjects;

/// <summary>
/// Contiene el resultado y métricas de ejecución de un filtro individual.
/// </summary>
/// <param name="Output">Contenido generado por el filtro.</param>
/// <param name="ExecutionTime">Tiempo de ejecución en milisegundos.</param>
public record FilterResult(
    string Output,
    long ExecutionTime);
