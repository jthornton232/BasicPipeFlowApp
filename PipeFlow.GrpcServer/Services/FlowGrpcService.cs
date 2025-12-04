using System.Linq;
using System.Threading.Tasks;
using Grpc.Core;
using Pipeflow.V1;
using BasicPipeFlowApp;
using DomainFlowKind = BasicPipeFlowApp.FlowKind;

public sealed class FlowGrpcService : FlowService.FlowServiceBase
{
    private readonly IFlowRunService _runner;

    public FlowGrpcService(IFlowRunService runner) => _runner = runner;

    public override async Task<Pipeflow.V1.FlowResponse> Compute(Pipeflow.V1.FlowRequest request, ServerCallContext context)
    {
        // Map proto -> domain
        var kind = request.Kind switch
        {
            Pipeflow.V1.FlowKind.Pipe => DomainFlowKind.Pipe,
            Pipeflow.V1.FlowKind.Channel => DomainFlowKind.Channel,
            _ => DomainFlowKind.Pipe
        };

        // GeometryParams in your domain are ints; round the doubles.
        var geo = new BasicPipeFlowApp.GeometryParams((int)System.Math.Round(request.Geometry.X),
                                     (int)System.Math.Round(request.Geometry.Y));

        var mesh = new BasicPipeFlowApp.MeshParams(request.Mesh.Nx, request.Mesh.Ny);

        var fluid = new BasicPipeFlowApp.FluidParams(request.Fluid.PressureDrop, request.Fluid.Viscosity);

        var req = new BasicPipeFlowApp.FlowRequest(kind, geo, mesh, fluid);

        // Run the solver (no CSV export here; pass null)
        var calc = await _runner.RunAsync(req, context.CancellationToken);

        var pos = calc.Position ?? [];
        var vel = calc.Velocity ?? [];

        // Build response
        var resp = new Pipeflow.V1.FlowResponse
        {
            Xmin = pos.Count > 0 ? pos.Min() : 0,
            Xmax = pos.Count > 0 ? pos.Max() : 0,
            Ymin = vel.Count > 0 ? vel.Min() : 0,
            Ymax = vel.Count > 0 ? vel.Max() : 0
        };
        resp.Position.AddRange(pos);
        resp.Velocity.AddRange(vel);

        // Optional: add some metrics (centerline velocity)
        if (vel.Count > 0)
        {
            resp.Metrics.Add("centerline_velocity_ms", vel.Max());
        }

        return resp;
    }
}
