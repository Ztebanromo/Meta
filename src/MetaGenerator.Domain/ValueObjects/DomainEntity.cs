namespace MetaGenerator.Domain.ValueObjects;

/// <summary>
/// Representa una entidad de dominio detectada durante el análisis.
/// </summary>
/// <param name="Name">Nombre de la entidad.</param>
/// <param name="Properties">Lista de propiedades o atributos (e.g., "Id: Guid", "Name: string").</param>
/// <param name="Relationships">Descripción de relaciones con otras entidades.</param>
public record DomainEntity(
    string Name,
    List<string> Properties,
    string Relationships);
