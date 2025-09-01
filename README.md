# QaaMS: Quantum-as-a-Microservice Framework

[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://opensource.org/licenses/Apache-2.0)
[![.NET](https://img.shields.io/badge/.NET-9.0%20%7C%20.NET%206.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Q#](https://img.shields.io/badge/Q%23-Microsoft%20Quantum-blue.svg)](https://docs.microsoft.com/en-us/azure/quantum/)
[![Python](https://img.shields.io/badge/Python-3.8%2B-blue.svg)](https://www.python.org/)
[![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)](https://www.docker.com/)
[![Kubernetes](https://img.shields.io/badge/Kubernetes-Ready-blue.svg)](https://kubernetes.io/)

## Overview

QaaMS (Quantum-as-a-Microservice) is a microservice framework that provides REST and gRPC APIs for quantum algorithms using Microsoft's Q# programming language and quantum simulator. The framework enables developers to integrate quantum computing capabilities into existing applications through familiar microservice patterns.

## Features

- **REST and gRPC APIs** for quantum algorithm execution
- **Microsoft Q# integration** with quantum simulator
- **Containerized deployment** with Docker and Kubernetes
- **Load testing** with Locust and performance visualization
- **Health monitoring** and observability
- **.NET 9.0 API layer** with .NET 6.0 core for Q# compatibility

## Supported Algorithms

- **Grover's Search**: Quantum search algorithm
- **QAOA**: Quantum Approximate Optimization Algorithm
- **Quantum RNG**: Quantum random number generation

## Quick Start

### Prerequisites

- .NET 9.0 SDK
- .NET 6.0 Runtime
- Docker (optional)
- Python 3.8+ (for load testing and visualization)

### Installation

```bash
# Clone the repository
git clone https://github.com/mateusyonathan/qaams.git
cd qaams

# Build the solution
dotnet build QaaMS.sln

# Install Python dependencies for benchmarking
cd benchmarks
pip install -r requirements.txt

# Run the API
cd ../src/QaaMS.Api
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
  "executionTimeMs": 1559,
  "backend": "QSharpSimulator",
  "shots": 1000,
  "completedAt": "2025-01-01T00:00:00Z",
  "metadata": {}
}
```

## Performance

Based on load testing with 5 concurrent users over 30 seconds:

- **Total Requests**: 60
- **Success Rate**: 100%
- **Average Response Time**: 2090ms
- **Throughput**: 2.0 requests/second

### Algorithm Performance

| Algorithm | Avg Response Time | Requests/sec |
|-----------|-------------------|--------------|
| Grover    | 1559ms           | 0.5          |
| QAOA      | 1535ms           | 0.6          |
| QRNG      | 6921ms           | 0.1          |

## Project Structure

```
qaams_project/
├── src/
│   ├── QaaMS.Api/          # .NET 9.0 API layer
│   ├── QaaMS.Core/         # .NET 6.0 core with Q# algorithms
│   └── QaaMS.Tests/        # Unit tests
├── deploy/                 # Docker and Kubernetes configs
├── benchmarks/            # Load testing and performance analysis
└── docs/                  # Documentation
```

## Load Testing

```bash
# Run load testing with Locust
cd benchmarks/locust
locust -f locustfile.py --host=https://localhost:54514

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

1. Create Q# algorithm in `src/QaaMS.Core/Algorithms/`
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

- [Microsoft Q# Documentation](https://docs.microsoft.com/en-us/azure/quantum/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Docker Documentation](https://docs.docker.com/)
- [Kubernetes Documentation](https://kubernetes.io/docs/)