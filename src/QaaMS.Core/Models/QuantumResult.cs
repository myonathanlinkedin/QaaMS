using System.Text.Json;

namespace QaaMS.Core.Models;

/// <summary>
/// Represents the result of a quantum algorithm execution
/// </summary>
public class QuantumResult
{
    /// <summary>
    /// The original request ID
    /// </summary>
    public string RequestId { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether the execution was successful
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Error message if execution failed
    /// </summary>
    public string? ErrorMessage { get; set; }
    
    /// <summary>
    /// Algorithm-specific results as JSON
    /// </summary>
    public JsonElement? Results { get; set; }
    
    /// <summary>
    /// Execution time in milliseconds
    /// </summary>
    public long ExecutionTimeMs { get; set; }
    
    /// <summary>
    /// Backend used for execution
    /// </summary>
    public string Backend { get; set; } = string.Empty;
    
    /// <summary>
    /// Number of shots executed
    /// </summary>
    public int Shots { get; set; }
    
    /// <summary>
    /// Timestamp when execution completed
    /// </summary>
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Additional metadata about the execution
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();
}
