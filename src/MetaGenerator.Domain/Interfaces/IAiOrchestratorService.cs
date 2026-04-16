using MetaGenerator.Domain.Entities;

namespace MetaGenerator.Domain.Interfaces;

/// <summary>
/// Contrato para el servicio encargado de orquestar la inteligencia artificial.
/// </summary>
public interface IAiOrchestratorService
{
    /// <summary>
    /// Ejecuta el pipeline completo o una fase específica para un contexto de proyecto dado.
    /// </summary>
    /// <param name="context">El contexto del proyecto que contiene el estado actual.</param>
    /// <returns>Tarea que representa la operación asíncrona.</returns>
    Task ExecutePipelineAsync(ProjectContext context);
}
