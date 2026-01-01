using Xunit;

namespace SmartAttendance.Tests;

public class PipelineTests
{
    [Fact]
    public void Pipeline_Should_Pass_Simple_Math()
    {
        // Arrange
        int x = 5;
        int y = 5;

        // Act
        int sum = x + y;

        // Assert
        Assert.Equal(10, sum); // This passes. If you change 10 to 11, the pipeline will STOP.
    }
}