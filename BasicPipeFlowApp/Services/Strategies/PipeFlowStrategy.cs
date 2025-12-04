using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services.Strategies
{
    public sealed class PipeFlowStrategy : IFlowCalculatorStrategy
    {
        public FlowKind Kind => FlowKind.Pipe;

        public FlowCalculator Create(MeshBuilder mesh, FluidProperties props) => new PipeFlowCalculator(mesh, props);
    }
}
