using System.Text.Json;
using QaaMS.Core.Interfaces;
using QaaMS.Core.Models;

namespace QaaMS.Api.Services;

/// <summary>
/// Service for executing Grover's quantum search algorithm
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
                Shots = request.Shots
            };
        }
        
        // Execute on backend using new method
        return await _backend.ExecuteGroverAsync(request);
    }
    
    public ValidationResult ValidateRequest(QuantumRequest request)
    {
        var result = new ValidationResult();
        
        if (string.IsNullOrEmpty(request.AlgorithmType) || 
            request.AlgorithmType.ToLower() != "grover")
        {
            result.Errors.Add("Algorithm type must be 'grover'");
        }
        
        // Validate parameters
        if (request.Parameters.ValueKind != JsonValueKind.Object)
        {
            result.Errors.Add("Parameters must be a JSON object");
        }
        else
        {
            var searchSpace = request.Parameters.TryGetProperty("searchSpace", out var spaceProp);
            if (!searchSpace || spaceProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("searchSpace parameter is required and must be a number");
            }
            else
            {
                var space = spaceProp.GetInt32();
                if (space <= 0 || space > 1024)
                {
                    // Match unit test expectation wording
                    if (space <= 0)
                    {
                        result.Errors.Add("searchSpace must be positive");
                    }
                    else
                    {
                        result.Errors.Add("searchSpace must be between 1 and 1024");
                    }
                }
            }
            
            var target = request.Parameters.TryGetProperty("target", out var targetProp);
            if (!target || targetProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("target parameter is required and must be a number");
            }
            else
            {
                var targetValue = targetProp.GetInt32();
                if (targetValue < 0)
                {
                    result.Errors.Add("target must be non-negative");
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
            Description = "Grover's quantum search algorithm for finding marked items in an unstructured database",
            Parameters = new List<ParameterDefinition>
            {
                new()
                {
                    Name = "searchSpace",
                    Type = "integer",
                    Required = true,
                    Description = "Size of the search space (number of items)",
                    MinValue = 1,
                    MaxValue = 1024
                },
                new()
                {
                    Name = "target",
                    Type = "integer",
                    Required = true,
                    Description = "Target item to find (index)",
                    MinValue = 0
                }
            },
            SupportedBackends = new List<string> { "QSharpSimulator" }
        };
    }
}
