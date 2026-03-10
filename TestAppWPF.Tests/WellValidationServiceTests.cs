using TestAppWPF.Models;
using TestAppWPF.Services;
using Xunit;

namespace TestAppWPF.Tests;

public sealed class WellValidationServiceTests
{
    [Fact]
    public void Validate_ShouldReturnError_WhenPorosityIsOutOfRange()
    {
        var rows = new List<RawIntervalRow>
        {
            new()
            {
                LineNumber = 2,
                WellId = "A-001",
                X = 100,
                Y = 200,
                DepthFrom = 0,
                DepthTo = 20,
                Rock = "Sandstone",
                Porosity = 1.5
            }
        };

        var service = new WellValidationService();

        var errors = service.Validate(rows);

        Assert.Contains(errors, e => e.Message.Contains("Porosity must be in range"));
    }
}