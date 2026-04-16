namespace MetaGenerator.Domain.Enums;

/// <summary>
/// Representa el estado de procesamiento de cada filtro individual.
/// </summary>
public enum FilterStatus
{
    /// <summary>
    /// El filtro está en espera de ser procesado.
    /// </summary>
    Pending,

    /// <summary>
    /// El filtro está siendo ejecutado actualmente.
    /// </summary>
    Processing,

    /// <summary>
    /// El filtro ha finalizado exitosamente.
    /// </summary>
    Completed,

    /// <summary>
    /// El procesamiento del filtro ha fallado.
    /// </summary>
    Failed
}
