using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using QaaMS.Api.Services;
using QaaMS.Core.Models;

namespace QaaMS.Api.Controllers;

/// <summary>
/// Controller for quantum random number generation
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RngController : ControllerBase
{
    private readonly RngService _rngService;
    private readonly ILogger<RngController> _logger;
    
    public RngController(RngService rngService, ILogger<RngController> logger)
    {
        _rngService = rngService;
        _logger = logger;
    }
    
    /// <summary>
    /// Generate quantum random numbers
    /// </summary>
    /// <param name="request">The quantum request</param>
    /// <returns>Quantum result</returns>
    [HttpPost]
    public async Task<ActionResult<QuantumResult>> Generate([FromBody] RngRequest request)
    {
        try
        {
            _logger.LogInformation("Generating quantum random numbers with {NumBits} bits", request.NumBits);
            
            var quantumRequest = new QuantumRequest
            {
                AlgorithmType = "rng",
                Parameters = JsonSerializer.SerializeToElement(new
                {
                    numBits = request.NumBits
                }),
                Backend = request.Backend ?? "simulator",
                Shots = request.Shots
            };
            
            var result = await _rngService.ExecuteAsync(quantumRequest);
            
            _logger.LogInformation("QRNG completed in {ExecutionTime}ms", result.ExecutionTimeMs);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating quantum random numbers");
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
        var schema = _rngService.GetSchema();
        return Ok(schema);
    }
}

/// <summary>
/// Request model for quantum random number generation
/// </summary>
public class RngRequest
{
    /// <summary>
    /// Number of bits per random number
    /// </summary>
    public int NumBits { get; set; } = 32;
    
    /// <summary>
    /// Target backend (simulator, azure, qiskit)
    /// </summary>
    public string? Backend { get; set; }
    
    /// <summary>
    /// Number of shots/iterations
    /// </summary>
    public int Shots { get; set; } = 1000;
}
