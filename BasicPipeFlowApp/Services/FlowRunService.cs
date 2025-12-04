using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services
{
    public sealed class FlowRunService : IFlowRunService
    {
        private readonly IGeometryService _geo;
        private readonly IMeshService _mesh;
        private readonly IFluidPropertyService _props;
        private readonly IFlowCalculatorFactory _factory;

        public FlowRunService(IGeometryService geo, IMeshService mesh, IFluidPropertyService props, IFlowCalculatorFactory factory)
        {
            _geo = geo ?? throw new ArgumentNullException(nameof(geo));
            _mesh = mesh ?? throw new ArgumentNullException(nameof(mesh));
            _props = props ?? throw new ArgumentNullException(nameof(props));
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public async Task<FlowCalculator> RunAsync(FlowRequest request, CancellationToken ct = default)
        {
            var geo = _geo.Build(request.Geometry, ct);
            var mesh = _mesh.Build(request.Mesh, geo, ct);
            var props = _props.Create(request.Fluid, ct);

            var strategy = _factory.Get(request.Kind);
            var calc = strategy.Create(mesh, props);

            await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                calc.computeFlow();
            }, ct);

            return calc;
        }
    }
}
