using QaaMS.Api.Services;
using QaaMS.Core.Backends;
using QaaMS.Core.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add gRPC services
builder.Services.AddGrpc();

// Register quantum backends
builder.Services.AddSingleton<IQuantumBackend, QSharpSimulatorBackend>();

// Register quantum services
builder.Services.AddScoped<GroverService>();
builder.Services.AddScoped<QaoaService>();
builder.Services.AddScoped<RngService>();

// Add CORS for web client access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Map gRPC services
app.MapGrpcService<QaaMS.Api.Services.QuantumGrpcService>();

// Health check endpoint
app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow });

// Root endpoint with service information
app.MapGet("/", () => new
{
    service = "QaaMS - Quantum-as-a-Microservice",
    version = "1.0.0",
    endpoints = new
    {
        rest = new
        {
            grover = "/api/grover",
            qaoa = "/api/qaoa",
            rng = "/api/rng"
        },
        grpc = "/quantum.QuantumService",
        health = "/health",
        swagger = "/swagger"
    }
});

app.Run();
