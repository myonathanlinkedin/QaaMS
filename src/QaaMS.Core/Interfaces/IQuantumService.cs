using QaaMS.Core.Models;

namespace QaaMS.Core.Interfaces;

/// <summary>
/// Interface for quantum service implementations
/// </summary>
public interface IQuantumService
{
    /// <summary>
    /// Name of the quantum algorithm/service
    /// </summary>
    string AlgorithmName { get; }
    
    /// <summary>
    /// Execute the quantum algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>The quantum result</returns>
    Task<QuantumResult> ExecuteAsync(QuantumRequest request);
    
    /// <summary>
    /// Validate the request parameters
    /// </summary>
    /// <param name="request">The request to validate</param>
    /// <returns>Validation result</returns>
    ValidationResult ValidateRequest(QuantumRequest request);
    
    /// <summary>
    /// Get supported parameters for this algorithm
    /// </summary>
    /// <returns>Parameter schema</returns>
    AlgorithmSchema GetSchema();
}

/// <summary>
/// Validation result for quantum requests
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

/// <summary>
/// Algorithm schema defining supported parameters
/// </summary>
public class AlgorithmSchema
{
    public string AlgorithmName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ParameterDefinition> Parameters { get; set; } = new();
    public List<string> SupportedBackends { get; set; } = new();
}

/// <summary>
/// Parameter definition for algorithm schema
/// </summary>
public class ParameterDefinition
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool Required { get; set; }
    public string Description { get; set; } = string.Empty;
    public object? DefaultValue { get; set; }
    public object? MinValue { get; set; }
    public object? MaxValue { get; set; }
}
