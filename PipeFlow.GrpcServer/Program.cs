using Grpc.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using BasicPipeFlowApp;
using Services = BasicPipeFlowApp.Services;
using Strategies = BasicPipeFlowApp.Services.Strategies;
using Pipeflow.V1;

var builder = WebApplication.CreateBuilder(args);

// Kestrel: HTTP/2 without TLS on port 50051 (good for Python insecure_channel)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(50051, o => o.Protocols = HttpProtocols.Http2);
    // If you also want HTTPS, add another Listen with UseHttps and HttpProtocols.Http2
});

builder.Services.AddGrpc();

// ----- Domain DI wiring -----
// Core services
builder.Services.AddSingleton<IGeometryService, Services.GeometryService>();
builder.Services.AddSingleton<IMeshService, Services.MeshService>();
builder.Services.AddSingleton<IFluidPropertyService, Services.FluidPropertyService>();
builder.Services.AddSingleton<IExportService, Services.ExportService>();

// Strategies + factory
builder.Services.AddSingleton<IFlowCalculatorStrategy, Strategies.PipeFlowStrategy>();
builder.Services.AddSingleton<IFlowCalculatorStrategy, Strategies.ChannelFlowStrategy>();
builder.Services.AddSingleton<IFlowCalculatorFactory, Strategies.FlowCalculatorFactory>();

// Orchestrator
builder.Services.AddTransient<IFlowRunService, Services.FlowRunService>();

var app = builder.Build();

// Map gRPC service
app.MapGrpcService<FlowGrpcService>();
app.MapGrpcService<ExportGrpcService>();


app.MapGet("/", () => "PipeFlow gRPC server is running. Use a gRPC client to call FlowService/Compute.");

app.Run();
