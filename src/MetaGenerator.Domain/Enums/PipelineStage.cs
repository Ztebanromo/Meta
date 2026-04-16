namespace MetaGenerator.Domain.Enums;

/// <summary>
/// Representa las 5 fases del orquestador en el pipeline de generación.
/// </summary>
public enum PipelineStage
{
    /// <summary>
    /// Fase de extracción de requisitos iniciales.
    /// </summary>
    Extraction,

    /// <summary>
    /// Definición del stack tecnológico sugerido.
    /// </summary>
    StackDefinition,

    /// <summary>
    /// Diseño de la arquitectura del sistema.
    /// </summary>
    ArchitectureDesign,

    /// <summary>
    /// Ingeniería de prompts para la generación de código.
    /// </summary>
    PromptEngineering,

    /// <summary>
    /// Fase final de scaffolding y generación de archivos.
    /// </summary>
    FinalScaffolding
}
