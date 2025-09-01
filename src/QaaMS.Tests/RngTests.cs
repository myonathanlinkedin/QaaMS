using Xunit;
using QaaMS.Core.Models;
using QaaMS.Core.Backends;
using QaaMS.Api.Services;
using System.Text.Json;

namespace QaaMS.Tests;

public class RngTests
{
    private readonly QSharpSimulatorBackend _backend;
    private readonly RngService _service;

    public RngTests()
    {
        _backend = new QSharpSimulatorBackend();
        _service = new RngService(_backend);
    }

    [Fact]
    public void RngService_ShouldHaveCorrectAlgorithmName()
    {
        Assert.Equal("QRNG", _service.AlgorithmName);
    }

    [Fact]
    public async Task RngService_ShouldExecuteValidRequest()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "rng",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                numBits = 32
            }),
            Shots = 100
        };

        // Act
        var result = await _service.ExecuteAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("QRNG", result.Metadata["algorithm"]);
        Assert.True(result.ExecutionTimeMs > 0);
    }

    [Fact]
    public void RngService_ShouldValidateRequestParameters()
    {
        // Arrange
        var request = new QuantumRequest
        {
            AlgorithmType = "rng",
            Parameters = JsonSerializer.SerializeToElement(new
            {
                numBits = 65 // Invalid - too high
            }),
            Shots = 100
        };

        // Act
        var validation = _service.ValidateRequest(request);

        // Assert
        Assert.False(validation.IsValid);
        Assert.Contains("numBits must be between 1 and 64", validation.Errors);
    }

    [Fact]
    public void RngService_ShouldReturnSchema()
    {
        // Act
        var schema = _service.GetSchema();

        // Assert
        Assert.Equal("QRNG", schema.AlgorithmName);
        Assert.Contains(schema.Parameters, p => p.Name == "numBits");
        Assert.Equal(32, schema.Parameters.First(p => p.Name == "numBits").DefaultValue);
    }
}
