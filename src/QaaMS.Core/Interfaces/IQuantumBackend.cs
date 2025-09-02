using QaaMS.Core.Models;

namespace QaaMS.Core.Interfaces;

/// <summary>
/// Interface for quantum backend implementations
/// </summary>
public interface IQuantumBackend
{
    /// <summary>
    /// Execute Grover's quantum search algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>The quantum result</returns>
    Task<QuantumResult> ExecuteGroverAsync(QuantumRequest request);
    
    /// <summary>
    /// Execute QAOA quantum optimization algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>The quantum result</returns>
    Task<QuantumResult> ExecuteQAOAAsync(QuantumRequest request);
    
    /// <summary>
    /// Execute quantum random number generation
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>The quantum result</returns>
    Task<QuantumResult> ExecuteRNGAsync(QuantumRequest request);
    
    /// <summary>
    /// Get current number of jobs
    /// </summary>
    /// <returns>Current job count</returns>
    int GetCurrentJobs();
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
