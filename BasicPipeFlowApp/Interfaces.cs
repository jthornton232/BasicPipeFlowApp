using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public enum FlowKind { Pipe, Channel }

    public record GeometryParams(int X, int Y);
    public record MeshParams(int Nx, int Ny);
    public record FluidParams(double PressureDrop, double Viscosity);
    
    public record FlowRequest(FlowKind Kind, GeometryParams Geometry, MeshParams Mesh, FluidParams Fluid);
    public record FlowResult(List<double> position, List<double> velocity);
    public record ExportRequest(FlowResult flow, string path, bool includeHeader);

    public interface IGeometryService
    {
        GeometryBuilder Build(GeometryParams p, CancellationToken ct = default);
    }

    public interface IMeshService
    {
        MeshBuilder Build(MeshParams p, GeometryBuilder geo, CancellationToken ct = default);
    }

    public interface IFluidPropertyService
    {
        FluidProperties Create(FluidParams p, CancellationToken ct = default);
    }

    public interface IFlowCalculatorStrategy
    {
        FlowKind Kind { get; }
        FlowCalculator Create(MeshBuilder mesh, FluidProperties props);
    }

    public interface IFlowCalculatorFactory
    {
        IFlowCalculatorStrategy Get(FlowKind kind);
    }

    public interface IExportService
    {
        Task ExportAsync(ExportRequest request, CancellationToken ct = default);
        Task ExportToStreamAsync(ExportRequest request, Stream destination, CancellationToken ct = default);
    }

    public interface IFlowRunService
    {
        Task<FlowCalculator> RunAsync(FlowRequest request, CancellationToken ct = default);
    }

}
