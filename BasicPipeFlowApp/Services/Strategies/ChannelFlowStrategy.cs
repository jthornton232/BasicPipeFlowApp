using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services.Strategies
{
    public sealed class ChannelFlowStrategy : IFlowCalculatorStrategy
    {
        public FlowKind Kind => FlowKind.Channel;

        public FlowCalculator Create(MeshBuilder mesh, FluidProperties props) => new ChannelFlowCalculator(mesh, props);
    }
}
