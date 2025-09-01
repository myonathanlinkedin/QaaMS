using QaaMS.Core.Models;

namespace QaaMS.Core.Interfaces;

/// <summary>
/// Interface for quantum backend implementations
/// </summary>
public interface IQuantumBackend
{
    /// <summary>
    /// Name of the backend
    /// </summary>
    string Name { get; }
    
    /// <summary>
    /// Whether the backend is available
    /// </summary>
    bool IsAvailable { get; }
    
    /// <summary>
    /// Maximum number of concurrent jobs supported
    /// </summary>
    int MaxConcurrentJobs { get; }
    
    /// <summary>
    /// Execute a quantum algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>The quantum result</returns>
    Task<QuantumResult> ExecuteAsync(QuantumRequest request);
    
    /// <summary>
    /// Check if the backend supports a specific algorithm
    /// </summary>
    /// <param name="algorithmType">Algorithm type to check</param>
    /// <returns>True if supported</returns>
    bool SupportsAlgorithm(string algorithmType);
    
    /// <summary>
    /// Get backend status and health information
    /// </summary>
    /// <returns>Status information</returns>
    Task<BackendStatus> GetStatusAsync();
}

/// <summary>
/// Backend status information
/// </summary>
public class BackendStatus
{
    public string Name { get; set; } = string.Empty;
    public bool IsHealthy { get; set; }
    public int CurrentJobs { get; set; }
    public int MaxJobs { get; set; }
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
