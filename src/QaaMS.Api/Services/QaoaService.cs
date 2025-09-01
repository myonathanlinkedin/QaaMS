using System.Text.Json;
using QaaMS.Core.Interfaces;
using QaaMS.Core.Models;

namespace QaaMS.Api.Services;

/// <summary>
/// Service for executing QAOA (Quantum Approximate Optimization Algorithm)
/// </summary>
public class QaoaService : IQuantumService
{
    private readonly IQuantumBackend _backend;
    
    public string AlgorithmName => "QAOA";
    
    public QaoaService(IQuantumBackend backend)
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
            request.AlgorithmType.ToLower() != "qaoa")
        {
            result.Errors.Add("Algorithm type must be 'qaoa'");
        }
        
        if (!_backend.SupportsAlgorithm("qaoa"))
        {
            result.Errors.Add("Backend does not support QAOA algorithm");
        }
        
        // Validate parameters
        if (request.Parameters.ValueKind != JsonValueKind.Object)
        {
            result.Errors.Add("Parameters must be a JSON object");
        }
        else
        {
            var numQubits = request.Parameters.TryGetProperty("numQubits", out var qubitsProp);
            if (!numQubits || qubitsProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("numQubits parameter is required and must be a number");
            }
            else
            {
                var qubits = qubitsProp.GetInt32();
                if (qubits <= 0 || qubits > 20)
                {
                    result.Errors.Add("numQubits must be between 1 and 20");
                }
            }
            
            var numLayers = request.Parameters.TryGetProperty("numLayers", out var layersProp);
            if (!numLayers || layersProp.ValueKind != JsonValueKind.Number)
            {
                result.Errors.Add("numLayers parameter is required and must be a number");
            }
            else
            {
                var layers = layersProp.GetInt32();
                if (layers <= 0 || layers > 10)
                {
                    result.Errors.Add("numLayers must be between 1 and 10");
                }
            }
            
            // Validate problem instance if provided
            if (request.Parameters.TryGetProperty("problemInstance", out var problemProp))
            {
                if (problemProp.ValueKind != JsonValueKind.Array)
                {
                    result.Errors.Add("problemInstance must be an array");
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
            Description = "Quantum Approximate Optimization Algorithm for solving combinatorial optimization problems",
            Parameters = new List<ParameterDefinition>
            {
                new()
                {
                    Name = "numQubits",
                    Type = "integer",
                    Required = true,
                    Description = "Number of qubits for the problem",
                    MinValue = 1,
                    MaxValue = 20
                },
                new()
                {
                    Name = "numLayers",
                    Type = "integer",
                    Required = true,
                    Description = "Number of QAOA layers (depth of the circuit)",
                    MinValue = 1,
                    MaxValue = 10
                },
                new()
                {
                    Name = "problemInstance",
                    Type = "array",
                    Required = false,
                    Description = "Problem instance as array of constraints or weights"
                }
            },
            SupportedBackends = new List<string> { "QSharpSimulator", "AzureQuantum", "Qiskit" }
        };
    }
}
