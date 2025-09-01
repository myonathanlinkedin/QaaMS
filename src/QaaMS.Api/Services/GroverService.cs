using System.Text.Json;
using QaaMS.Core.Interfaces;
using QaaMS.Core.Models;

namespace QaaMS.Api.Services;

/// <summary>
/// Service for executing Grover's search algorithm
/// </summary>
public class GroverService : IQuantumService
{
    private readonly IQuantumBackend _backend;
    
    public string AlgorithmName => "Grover";
    
    public GroverService(IQuantumBackend backend)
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
            request.AlgorithmType.ToLower() != "grover")
        {
            result.Errors.Add("Algorithm type must be 'grover'");
        }
        
        if (!_backend.SupportsAlgorithm("grover"))
        {
            result.Errors.Add("Backend does not support Grover's algorithm");
        }
        
        // Validate parameters
        if (request.Parameters.ValueKind != JsonValueKind.Object)
        {
            result.Errors.Add("Parameters must be a JSON object");
        }
        else
        {
            var searchSpace = request.Parameters.TryGetProperty("searchSpace", out var searchSpaceProp);
            if (!searchSpace || searchSpaceProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("searchSpace parameter is required and must be a number");
            }
            else if (searchSpaceProp.GetInt32() <= 0)
            {
                result.Errors.Add("searchSpace must be positive");
            }
            
            var target = request.Parameters.TryGetProperty("target", out var targetProp);
            if (!target || targetProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("target parameter is required and must be a number");
            }
            else if (target && searchSpace)
            {
                var targetValue = targetProp.GetInt32();
                var searchSpaceValue = searchSpaceProp.GetInt32();
                if (targetValue < 0 || targetValue >= searchSpaceValue)
                {
                    result.Errors.Add("target must be within search space range [0, searchSpace)");
                }
            }
        }
        
        if (request.Shots <= 0)
        {
            result.Errors.Add("Shots must be positive");
        }
        
        result.IsValid = result.Errors.Count == 0;
        return result;
    }
    
    public AlgorithmSchema GetSchema()
    {
        return new AlgorithmSchema
        {
            AlgorithmName = AlgorithmName,
            Description = "Grover's quantum search algorithm for finding marked elements in unstructured databases",
            Parameters = new List<ParameterDefinition>
            {
                new()
                {
                    Name = "searchSpace",
                    Type = "integer",
                    Required = true,
                    Description = "Size of the search space (must be a power of 2)",
                    MinValue = 1,
                    MaxValue = 1024
                },
                new()
                {
                    Name = "target",
                    Type = "integer",
                    Required = true,
                    Description = "Target value to find in the search space",
                    MinValue = 0
                }
            },
            SupportedBackends = new List<string> { "QSharpSimulator", "AzureQuantum", "Qiskit" }
        };
    }
}
