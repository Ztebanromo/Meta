namespace MetaGenerator.Domain.ValueObjects;

/// <summary>
/// Define el stack tecnológico detectado y validado para el proyecto.
/// </summary>
/// <param name="Language">Lenguaje de programación principal.</param>
/// <param name="Framework">Framework de desarrollo.</param>
/// <param name="Database">Motor de base de datos.</param>
/// <param name="ArchitecturePattern">Patrón arquitectónico (e.g., Clean Architecture, Microservices).</param>
public record TechnicalStack(
    string Language,
    string Framework,
    string Database,
    string ArchitecturePattern);
