using MetaGenerator.Domain.Enums;
using MetaGenerator.Domain.ValueObjects;

namespace MetaGenerator.Domain.Entities;

/// <summary>
/// Entidad raíz (Aggregate Root) que orquesta el estado del proyecto y sus reglas de negocio.
/// </summary>
/// <param name="projectId">Identificador único del proyecto.</param>
/// <param name="name">Nombre del proyecto.</param>
/// <param name="rawInput">Entrada bruta (texto o descripción) proporcionada por el usuario.</param>
public class ProjectContext(Guid projectId, string name, string rawInput)
{
    public Guid ProjectId { get; } = projectId;
    public string Name { get; private set; } = name;
    public string RawInput { get; } = rawInput;
    public PipelineStage CurrentStage { get; private set; } = PipelineStage.Extraction;
    public string ExecutiveSummary { get; private set; } = string.Empty;
    public TechnicalStack? TechnicalStack { get; private set; }
    public List<DomainEntity> DomainEntities { get; } = [];

    /// <summary>
    /// Actualiza la fase actual del orquestador.
    /// Valida que el flujo sea unidireccional (hacia adelante).
    /// </summary>
    /// <param name="nextStage">La siguiente fase a la que se desea avanzar.</param>
    /// <exception cref="InvalidOperationException">Se lanza si se intenta retroceder a una fase previa.</exception>
    public void UpdateStage(PipelineStage nextStage)
    {
        if ((int)nextStage < (int)CurrentStage)
        {
            throw new InvalidOperationException(
                $"Transición inválida: No se puede retroceder de {CurrentStage} a {nextStage}. El flujo debe ser progresivo.");
        }

        CurrentStage = nextStage;
    }

    /// <summary>
    /// Establece el resumen ejecutivo generado por la IA.
    /// </summary>
    public void SetExecutiveSummary(string summary) => ExecutiveSummary = summary;

    /// <summary>
    /// Asigna el stack tecnológico definido para el proyecto.
    /// </summary>
    public void SetTechnicalStack(TechnicalStack stack) => TechnicalStack = stack;

    /// <summary>
    /// Agrega una entidad de dominio detectada a la lista global.
    /// </summary>
    public void AddDomainEntity(DomainEntity entity) => DomainEntities.Add(entity);
}
