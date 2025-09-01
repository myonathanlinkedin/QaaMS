using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using QaaMS.Api.Services;
using QaaMS.Core.Models;

namespace QaaMS.Api.Controllers;

/// <summary>
/// Controller for Grover's quantum search algorithm
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GroverController : ControllerBase
{
    private readonly GroverService _groverService;
    private readonly ILogger<GroverController> _logger;
    
    public GroverController(GroverService groverService, ILogger<GroverController> logger)
    {
        _groverService = groverService;
        _logger = logger;
    }
    
    /// <summary>
    /// Execute Grover's search algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>Quantum result</returns>
    [HttpPost]
    public async Task<ActionResult<QuantumResult>> Execute([FromBody] GroverRequest request)
    {
        try
        {
            _logger.LogInformation("Executing Grover's algorithm with searchSpace: {SearchSpace}, target: {Target}", 
                request.SearchSpace, request.Target);
            
            var quantumRequest = new QuantumRequest
            {
                AlgorithmType = "grover",
                Parameters = JsonSerializer.SerializeToElement(new
                {
                    searchSpace = request.SearchSpace,
                    target = request.Target
                }),
                Backend = request.Backend ?? "simulator",
                Shots = request.Shots
            };
            
            var result = await _groverService.ExecuteAsync(quantumRequest);
            
            _logger.LogInformation("Grover's algorithm completed in {ExecutionTime}ms", result.ExecutionTimeMs);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing Grover's algorithm");
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }
    
    /// <summary>
    /// Get algorithm schema and supported parameters
    /// </summary>
    /// <returns>Algorithm schema</returns>
    [HttpGet("schema")]
    public ActionResult GetSchema()
    {
        var schema = _groverService.GetSchema();
        return Ok(schema);
    }
}

/// <summary>
/// Request model for Grover's algorithm
/// </summary>
public class GroverRequest
{
    /// <summary>
    /// Size of the search space (must be a power of 2)
    /// </summary>
    public int SearchSpace { get; set; }
    
    /// <summary>
    /// Target value to find in the search space
    /// </summary>
    public int Target { get; set; }
    
    /// <summary>
    /// Target backend (simulator, azure, qiskit)
    /// </summary>
    public string? Backend { get; set; }
    
    /// <summary>
    /// Number of shots/iterations
    /// </summary>
    public int Shots { get; set; } = 1000;
}
