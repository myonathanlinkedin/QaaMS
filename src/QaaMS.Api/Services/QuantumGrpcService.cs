using Grpc.Core;
using System.Text.Json;
using QaaMS.Core.Models;

namespace QaaMS.Api.Services;

/// <summary>
/// gRPC service implementation for quantum algorithms
/// </summary>
public class QuantumGrpcService : Protos.QuantumService.QuantumServiceBase
{
    private readonly GroverService _groverService;
    private readonly QaoaService _qaoaService;
    private readonly RngService _rngService;
    private readonly ILogger<QuantumGrpcService> _logger;
    
    public QuantumGrpcService(
        GroverService groverService,
        QaoaService qaoaService,
        RngService rngService,
        ILogger<QuantumGrpcService> logger)
    {
        _groverService = groverService;
        _qaoaService = qaoaService;
        _rngService = rngService;
        _logger = logger;
    }
    
    public override async Task<Protos.QuantumResult> RunGrover(Protos.GroverRequest request, ServerCallContext context)
    {
        try
        {
            _logger.LogInformation("gRPC: Executing Grover's algorithm with searchSpace: {SearchSpace}, target: {Target}", 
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
            
            return new Protos.QuantumResult
            {
                RequestId = result.RequestId,
                Success = result.Success,
                ErrorMessage = result.ErrorMessage ?? "",
                ResultsJson = result.Results?.ToString() ?? "",
                ExecutionTimeMs = result.ExecutionTimeMs,
                Backend = result.Backend,
                Shots = result.Shots,
                CompletedAt = result.CompletedAt.ToString("O")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "gRPC: Error executing Grover's algorithm");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
    
    public override async Task<Protos.QuantumResult> RunQaoa(Protos.QaoaRequest request, ServerCallContext context)
    {
        try
        {
            _logger.LogInformation("gRPC: Executing QAOA with {NumQubits} qubits, {NumLayers} layers", 
                request.NumQubits, request.NumLayers);
            
            var quantumRequest = new QuantumRequest
            {
                AlgorithmType = "qaoa",
                Parameters = JsonSerializer.SerializeToElement(new
                {
                    numQubits = request.NumQubits,
                    numLayers = request.NumLayers,
                    problemInstance = request.ProblemInstance.ToArray()
                }),
                Backend = request.Backend ?? "simulator",
                Shots = request.Shots
            };
            
            var result = await _qaoaService.ExecuteAsync(quantumRequest);
            
            return new Protos.QuantumResult
            {
                RequestId = result.RequestId,
                Success = result.Success,
                ErrorMessage = result.ErrorMessage ?? "",
                ResultsJson = result.Results?.ToString() ?? "",
                ExecutionTimeMs = result.ExecutionTimeMs,
                Backend = result.Backend,
                Shots = result.Shots,
                CompletedAt = result.CompletedAt.ToString("O")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "gRPC: Error executing QAOA");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
    
    public override async Task<Protos.QuantumResult> RunRng(Protos.RngRequest request, ServerCallContext context)
    {
        try
        {
            _logger.LogInformation("gRPC: Generating quantum random numbers with {NumBits} bits", request.NumBits);
            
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
            
            return new Protos.QuantumResult
            {
                RequestId = result.RequestId,
                Success = result.Success,
                ErrorMessage = result.ErrorMessage ?? "",
                ResultsJson = result.Results?.ToString() ?? "",
                ExecutionTimeMs = result.ExecutionTimeMs,
                Backend = result.Backend,
                Shots = result.Shots,
                CompletedAt = result.CompletedAt.ToString("O")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "gRPC: Error generating quantum random numbers");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
    
    public override Task<Protos.AlgorithmSchema> GetGroverSchema(Protos.Empty request, ServerCallContext context)
    {
        var schema = _groverService.GetSchema();
        return Task.FromResult(new Protos.AlgorithmSchema
        {
            AlgorithmName = schema.AlgorithmName,
            Description = schema.Description,
            SupportedBackends = { schema.SupportedBackends }
        });
    }
    
    public override Task<Protos.AlgorithmSchema> GetQaoaSchema(Protos.Empty request, ServerCallContext context)
    {
        var schema = _qaoaService.GetSchema();
        return Task.FromResult(new Protos.AlgorithmSchema
        {
            AlgorithmName = schema.AlgorithmName,
            Description = schema.Description,
            SupportedBackends = { schema.SupportedBackends }
        });
    }
    
    public override Task<Protos.AlgorithmSchema> GetRngSchema(Protos.Empty request, ServerCallContext context)
    {
        var schema = _rngService.GetSchema();
        return Task.FromResult(new Protos.AlgorithmSchema
        {
            AlgorithmName = schema.AlgorithmName,
            Description = schema.Description,
            SupportedBackends = { schema.SupportedBackends }
        });
    }
}
