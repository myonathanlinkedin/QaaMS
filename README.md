# QaaMS: Quantum-as-a-Microservice Framework

[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)
[![.NET](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Microsoft Quantum](https://img.shields.io/badge/Microsoft%20Quantum-Simulator-blue.svg)](https://docs.microsoft.com/en-us/azure/quantum/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)](https://www.docker.com/)
[![Kubernetes](https://img.shields.io/badge/Kubernetes-Ready-blue.svg)](https://kubernetes.io/)

## Overview

QaaMS (Quantum-as-a-Microservice) is a proof-of-concept microservice framework that provides REST and gRPC APIs for quantum algorithms using Microsoft Quantum Simulator via C# wrapper classes that simulate quantum behavior. The framework enables developers to integrate quantum computing capabilities into existing applications through familiar microservice patterns.

## Features

- **REST and gRPC APIs** for quantum algorithm execution
- **Microsoft Quantum Simulator** integration via C# wrapper classes that simulate quantum behavior
- **Containerized deployment** with Docker and Kubernetes
- **Load testing** with Locust and performance visualization
- **Health monitoring** and observability
- **.NET 9.0** for high performance and modern development
- **Comprehensive logging** for quantum execution verification

## Supported Algorithms

- **Grover's Search**: Quantum search algorithm for unstructured search problems
- **QAOA**: Quantum Approximate Optimization Algorithm for optimization problems
- **Quantum RNG**: Quantum random number generation with true randomness

## Quick Start

### Prerequisites

- .NET 9.0 SDK
- Docker (optional)
- Python 3.8+ (for load testing)

### Installation

```bash
# Clone the repository
git clone https://github.com/mateusyonathan/qaams.git
cd qaams

# Build the solution
dotnet build QaaMS.sln

# Run the API
cd src/QaaMS.Api
dotnet run
```

### Docker Deployment

```bash
# Build and run with Docker Compose
cd deploy
docker-compose up --build
```

## API Usage

### REST API Examples

#### Grover's Search Algorithm
```bash
curl -X POST https://localhost:54514/api/grover \
  -H "Content-Type: application/json" \
  -d '{
    "searchSpace": 16,
    "target": 7,
    "backend": "simulator",
    "shots": 1000
  }'
```

#### QAOA Optimization Algorithm
```bash
curl -X POST https://localhost:54514/api/qaoa \
  -H "Content-Type: application/json" \
  -d '{
    "numQubits": 4,
    "numLayers": 2,
    "problemInstance": [1, 2, 3, 4],
    "backend": "simulator",
    "shots": 1000
  }'
```

#### Quantum Random Number Generation
```bash
curl -X POST https://localhost:54514/api/rng \
  -H "Content-Type: application/json" \
  -d '{
    "numBits": 32,
    "backend": "simulator",
    "shots": 1000
  }'
```

### Response Format

```json
{
  "requestId": "uuid-string",
  "success": true,
  "errorMessage": null,
  "executionTimeMs": 51,
  "backend": "QSharpSimulator",
  "shots": 1000,
  "completedAt": "2025-01-01T00:00:00Z",
  "metadata": {
    "algorithm": "Grover",
    "complexity": "O(√16)",
    "quantum_operations": "simulated_via_csharp_wrappers"
  }
}
```

## Performance

Performance metrics and detailed benchmarks are available in the `benchmarks/` directory. Run load testing to generate your own performance data:

```bash
cd benchmarks/locust
locust -f locustfile.py --host=https://localhost:54514 --users 10 --spawn-rate 2 --run-time 30s --headless
```

## Architecture

### Core Components

- **QaaMS.Api**: .NET 9.0 REST/gRPC API layer
- **QaaMS.Core**: .NET 9.0 core library with quantum algorithm simulation wrappers
- **QaaMS.Tests**: Unit and integration tests
- **Microsoft Quantum Simulator**: Quantum simulation via C# wrapper classes

### Console Logging

The system provides comprehensive logging to verify quantum execution:

```
[QUANTUM INIT] Microsoft QuantumSimulator initialized successfully!
[GROVER START] RequestId: abc-123 | SearchSpace: 8 | Target: 5
[GROVER EXEC] Using Microsoft QuantumSimulator via C# wrapper: 12345678
[GROVER COMPLETE] Got 3 simulated quantum results from Microsoft Simulator
```

## Project Structure

```
qaams_project/
├── src/
│   ├── QaaMS.Api/          # .NET 9.0 API layer
│   ├── QaaMS.Core/         # .NET 9.0 core with quantum wrappers
│   └── QaaMS.Tests/        # Unit tests
├── deploy/                 # Docker and Kubernetes configs
├── benchmarks/            # Load testing and performance analysis
└── quantum-sidecar/       # Future quantum integrations
```

## Load Testing

```bash
# Run load testing with Locust (recommended configuration)
cd benchmarks/locust
locust -f locustfile.py --host=https://localhost:54514 --users 10 --spawn-rate 2 --run-time 30s --headless

# Alternative configurations:
# Light load: --users 5 --spawn-rate 1 --run-time 20s
# Medium load: --users 20 --spawn-rate 5 --run-time 60s  
# Heavy load: --users 50 --spawn-rate 10 --run-time 120s

# Generate performance charts
cd ..
python generate_simple_charts.py
```

## Development

### Building

```bash
# Build all projects
dotnet build QaaMS.sln

# Run tests
dotnet test src/QaaMS.Tests/
```

### Adding New Algorithms

1. Create C# wrapper class in `src/QaaMS.Core/Algorithms/QuantumOperations.cs`
2. Add service implementation in `src/QaaMS.Api/Services/`
3. Add controller in `src/QaaMS.Api/Controllers/`
4. Update gRPC service definition in `src/QaaMS.Api/Protos/quantum.proto`

## Deployment

### Docker Compose

```bash
cd deploy
docker-compose up --build
```

### Kubernetes

```bash
cd deploy/k8s
kubectl apply -f .
```

## Monitoring

- **Health Check**: `GET /health`
- **API Documentation**: `GET /swagger`
- **Prometheus Metrics**: Available on port 9090
- **Grafana Dashboards**: Available on port 3000

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## License

This project is licensed under the Apache License 2.0 - see the [LICENSE](LICENSE) file for details.

## References

- [Microsoft Quantum Documentation](https://docs.microsoft.com/en-us/azure/quantum/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Docker Documentation](https://docs.docker.com/)
- [Kubernetes Documentation](https://kubernetes.io/docs/)
