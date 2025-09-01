using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using QaaMS.Api.Services;
using QaaMS.Core.Models;

namespace QaaMS.Api.Controllers;

/// <summary>
/// Controller for QAOA (Quantum Approximate Optimization Algorithm)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class QaoaController : ControllerBase
{
    private readonly QaoaService _qaoaService;
    private readonly ILogger<QaoaController> _logger;
    
    public QaoaController(QaoaService qaoaService, ILogger<QaoaController> logger)
    {
        _qaoaService = qaoaService;
        _logger = logger;
    }
    
    /// <summary>
    /// Execute QAOA algorithm
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>Quantum result</returns>
    [HttpPost]
    public async Task<ActionResult<QuantumResult>> Execute([FromBody] QaoaRequest request)
    {
        try
        {
            _logger.LogInformation("Executing QAOA with {NumQubits} qubits, {NumLayers} layers", 
                request.NumQubits, request.NumLayers);
            
            var quantumRequest = new QuantumRequest
            {
                AlgorithmType = "qaoa",
                Parameters = JsonSerializer.SerializeToElement(new
                {
                    numQubits = request.NumQubits,
                    numLayers = request.NumLayers,
                    problemInstance = request.ProblemInstance
                }),
                Backend = request.Backend ?? "simulator",
                Shots = request.Shots
            };
            
            var result = await _qaoaService.ExecuteAsync(quantumRequest);
            
            _logger.LogInformation("QAOA completed in {ExecutionTime}ms", result.ExecutionTimeMs);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing QAOA");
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
        var schema = _qaoaService.GetSchema();
        return Ok(schema);
    }
}

/// <summary>
/// Request model for QAOA algorithm
/// </summary>
public class QaoaRequest
{
    /// <summary>
    /// Number of qubits for the problem
    /// </summary>
    public int NumQubits { get; set; }
    
    /// <summary>
    /// Number of QAOA layers (depth of the circuit)
    /// </summary>
    public int NumLayers { get; set; }
    
    /// <summary>
    /// Problem instance as array of constraints or weights
    /// </summary>
    public int[]? ProblemInstance { get; set; }
    
    /// <summary>
    /// Target backend (simulator, azure, qiskit)
    /// </summary>
    public string? Backend { get; set; }
    
    /// <summary>
    /// Number of shots/iterations
    /// </summary>
    public int Shots { get; set; } = 1000;
}
