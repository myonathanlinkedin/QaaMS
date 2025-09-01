using Xunit;
using QaaMS.Core.Models;
using QaaMS.Core.Backends;
using QaaMS.Api.Services;
using System.Text.Json;

namespace QaaMS.Tests;

public class GroverTests
{
    private readonly QSharpSimulatorBackend _backend;
    private readonly GroverService _service;

    public GroverTests()
    {
        _backend = new QSharpSimulatorBackend();
        _service = new GroverService(_backend);
    }

    [Fact]
    public void GroverService_ShouldHaveCorrectAlgorithmName()
    {
        Assert.Equal("Grover", _service.AlgorithmName);
    }

    [Fact]
    public async Task GroverService_ShouldExecuteValidRequest()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "grover",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                searchSpace = 8,
                target = 5
            }),
            Shots = 100
        };

        // Act
        var result = await _service.ExecuteAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Grover", result.Metadata["algorithm"]);
        Assert.True(result.ExecutionTimeMs > 0);
    }

    [Fact]
    public void GroverService_ShouldValidateRequestParameters()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "grover",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                searchSpace = -1, // Invalid
                target = 5
            }),
            Shots = 100
        };

        // Act
        var validation = _service.ValidateRequest(request);

        // Assert
        Assert.False(validation.IsValid);
        Assert.Contains("searchSpace must be positive", validation.Errors);
    }

    [Fact]
    public void GroverService_ShouldReturnSchema()
    {
        // Act
        var schema = _service.GetSchema();

        // Assert
        Assert.Equal("Grover", schema.AlgorithmName);
        Assert.Contains(schema.Parameters, p => p.Name == "searchSpace");
        Assert.Contains(schema.Parameters, p => p.Name == "target");
    }
}
