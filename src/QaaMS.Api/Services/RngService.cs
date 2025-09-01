using System.Text.Json;
using QaaMS.Core.Interfaces;
using QaaMS.Core.Models;

namespace QaaMS.Api.Services;

/// <summary>
/// Service for quantum random number generation
/// </summary>
public class RngService : IQuantumService
{
    private readonly IQuantumBackend _backend;
    
    public string AlgorithmName => "QRNG";
    
    public RngService(IQuantumBackend backend)
    {
        _backend = backend;
    }
    
    public async Task<QuantumResult> ExecuteAsync(QuantumRequest request)
    {
        // Validate request
        var validation = ValidateRequest(request);
        if (!validation.IsValid)
        {
            return new QuantumResult
            {
                RequestId = request.RequestId,
                Success = false,
                ErrorMessage = string.Join("; ", validation.Errors),
                Backend = _backend.Name,
                Shots = request.Shots
            };
        }
        
        // Execute on backend
        return await _backend.ExecuteAsync(request);
    }
    
    public ValidationResult ValidateRequest(QuantumRequest request)
    {
        var result = new ValidationResult();
        
        if (string.IsNullOrEmpty(request.AlgorithmType) || 
            request.AlgorithmType.ToLower() != "rng")
        {
            result.Errors.Add("Algorithm type must be 'rng'");
        }
        
        if (!_backend.SupportsAlgorithm("rng"))
        {
            result.Errors.Add("Backend does not support QRNG algorithm");
        }
        
        // Validate parameters
        if (request.Parameters.ValueKind != JsonValueKind.Object)
        {
            result.Errors.Add("Parameters must be a JSON object");
        }
        else
        {
            var numBits = request.Parameters.TryGetProperty("numBits", out var bitsProp);
            if (!numBits || bitsProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("numBits parameter is required and must be a number");
            }
            else
            {
                var bits = bitsProp.GetInt32();
                if (bits <= 0 || bits > 64)
                {
                    result.Errors.Add("numBits must be between 1 and 64");
                }
            }
        }
        
        if (request.Shots <= 0)
        {
            result.Errors.Add("Shots must be positive");
        }
        else if (request.Shots > 10000)
        {
            result.Warnings.Add("Large number of shots may take significant time");
        }
        
        result.IsValid = result.Errors.Count == 0;
        return result;
    }
    
    public AlgorithmSchema GetSchema()
    {
        return new AlgorithmSchema
        {
            AlgorithmName = AlgorithmName,
            Description = "Quantum Random Number Generation using quantum superposition and measurement",
            Parameters = new List<ParameterDefinition>
            {
                new()
                {
                    Name = "numBits",
                    Type = "integer",
                    Required = true,
                    Description = "Number of bits per random number",
                    MinValue = 1,
                    MaxValue = 64,
                    DefaultValue = 32
                }
            },
            SupportedBackends = new List<string> { "QSharpSimulator", "AzureQuantum", "Qiskit" }
        };
    }
}
