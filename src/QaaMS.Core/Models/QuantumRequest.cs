using System.Text.Json;

namespace QaaMS.Core.Models;

/// <summary>
/// Represents a request to execute a quantum algorithm
/// </summary>
public class QuantumRequest
{
    /// <summary>
    /// The type of quantum algorithm to execute
    /// </summary>
    public string AlgorithmType { get; set; } = string.Empty;
    
    /// <summary>
    /// Algorithm-specific parameters as JSON
    /// </summary>
    public JsonElement Parameters { get; set; }
    
    /// <summary>
    /// Target backend to execute on (simulator, azure, qiskit)
    /// </summary>
    public string Backend { get; set; } = "simulator";
    
    /// <summary>
    /// Number of shots/iterations for the algorithm
    /// </summary>
    public int Shots { get; set; } = 1000;
    
    /// <summary>
    /// Request ID for tracking
    /// </summary>
    public string RequestId { get; set; } = Guid.NewGuid().ToString();
    
    /// <summary>
    /// Timestamp when request was created
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
