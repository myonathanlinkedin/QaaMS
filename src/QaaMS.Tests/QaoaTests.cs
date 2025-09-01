using Xunit;
using QaaMS.Core.Models;
using QaaMS.Core.Backends;
using QaaMS.Api.Services;
using System.Text.Json;

namespace QaaMS.Tests;

public class QaoaTests
{
    private readonly QSharpSimulatorBackend _backend;
    private readonly QaoaService _service;

    public QaoaTests()
    {
        _backend = new QSharpSimulatorBackend();
        _service = new QaoaService(_backend);
    }

    [Fact]
    public void QaoaService_ShouldHaveCorrectAlgorithmName()
    {
        Assert.Equal("QAOA", _service.AlgorithmName);
    }

    [Fact]
    public async Task QaoaService_ShouldExecuteValidRequest()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "qaoa",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                numQubits = 4,
                numLayers = 2,
                problemInstance = new int[] { 1, 2, 3, 4 }
            }),
            Shots = 100
        };

        // Act
        var result = await _service.ExecuteAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("QAOA", result.Metadata["algorithm"]);
        Assert.True(result.ExecutionTimeMs > 0);
    }

    [Fact]
    public void QaoaService_ShouldValidateRequestParameters()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "qaoa",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                numQubits = 25, // Invalid - too high
                numLayers = 2
            }),
            Shots = 100
        };

        // Act
        var validation = _service.ValidateRequest(request);

        // Assert
        Assert.False(validation.IsValid);
        Assert.Contains("numQubits must be between 1 and 20", validation.Errors);
    }

    [Fact]
    public void QaoaService_ShouldReturnSchema()
    {
        // Act
        var schema = _service.GetSchema();

        // Assert
        Assert.Equal("QAOA", schema.AlgorithmName);
        Assert.Contains(schema.Parameters, p => p.Name == "numQubits");
        Assert.Contains(schema.Parameters, p => p.Name == "numLayers");
    }
}
