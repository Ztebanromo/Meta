using MetaGenerator.Domain.Entities;
using MetaGenerator.Domain.Enums;
using Xunit;

namespace MetaGenerator.Domain.Tests;

public class ProjectContextTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithExtractionStage()
    {
        // Arrange
        var projectId = Guid.NewGuid();
        var name = "Test Project";
        var input = "Some input description";

        // Act
        var context = new ProjectContext(projectId, name, input);

        // Assert
        Assert.Equal(projectId, context.ProjectId);
        Assert.Equal(name, context.Name);
        Assert.Equal(input, context.RawInput);
        Assert.Equal(PipelineStage.Extraction, context.CurrentStage);
    }

    [Fact]
    public void UpdateStage_ShouldAdvanceStage_WhenMovingForward()
    {
        // Arrange
        var context = new ProjectContext(Guid.NewGuid(), "Test", "Input");

        // Act
        context.UpdateStage(PipelineStage.StackDefinition);

        // Assert
        Assert.Equal(PipelineStage.StackDefinition, context.CurrentStage);
    }

    [Fact]
    public void UpdateStage_ShouldThrowException_WhenMovingBackward()
    {
        // Arrange
        var context = new ProjectContext(Guid.NewGuid(), "Test", "Input");
        context.UpdateStage(PipelineStage.StackDefinition);
        context.UpdateStage(PipelineStage.ArchitectureDesign);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => 
            context.UpdateStage(PipelineStage.Extraction));
        
        Assert.Contains("No se puede retroceder", exception.Message);
    }

    [Fact]
    public void UpdateStage_ShouldStayInSameStage_WhenUpdatingToCurrent()
    {
        // Arrange
        var context = new ProjectContext(Guid.NewGuid(), "Test", "Input");
        context.UpdateStage(PipelineStage.StackDefinition);

        // Act
        context.UpdateStage(PipelineStage.StackDefinition);

        // Assert
        Assert.Equal(PipelineStage.StackDefinition, context.CurrentStage);
    }
}
