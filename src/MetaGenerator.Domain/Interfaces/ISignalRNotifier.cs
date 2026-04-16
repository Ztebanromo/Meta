using MetaGenerator.Domain.Enums;

namespace MetaGenerator.Domain.Interfaces;

/// <summary>
/// Contrato para notificaciones en tiempo real al frontend mediante SignalR.
/// </summary>
public interface ISignalRNotifier
{
    /// <summary>
    /// Envía una actualización del estado del pipeline para un proyecto específico.
    /// </summary>
    /// <param name="projectId">ID del proyecto.</param>
    /// <param name="stage">Nueva fase alcanzada.</param>
    /// <param name="status">Estado del filtro (si aplica).</param>
    /// <param name="message">Mensaje informativo opcional.</param>
    Task NotifyProjectUpdateAsync(Guid projectId, PipelineStage stage, FilterStatus status, string? message = null);
}
