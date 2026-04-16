using MetaGenerator.Domain.Entities;

namespace MetaGenerator.Domain.Interfaces;

/// <summary>
/// Contrato para la persistencia de los contextos de proyecto.
/// </summary>
public interface IProjectRepository
{
    /// <summary>
    /// Obtiene un proyecto por su identificador único.
    /// </summary>
    Task<ProjectContext?> GetByIdAsync(Guid projectId);

    /// <summary>
    /// Guarda o actualiza el estado de un proyecto.
    /// </summary>
    Task SaveAsync(ProjectContext context);

    /// <summary>
    /// Lista todos los proyectos disponibles (básico).
    /// </summary>
    Task<IEnumerable<ProjectContext>> GetAllAsync();
}
