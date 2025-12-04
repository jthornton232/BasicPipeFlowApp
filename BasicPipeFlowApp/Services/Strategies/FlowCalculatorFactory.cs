using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services.Strategies
{
    public sealed class FlowCalculatorFactory : IFlowCalculatorFactory
    {
        private readonly IReadOnlyDictionary<FlowKind, IFlowCalculatorStrategy> _map;

        public FlowCalculatorFactory(IEnumerable<IFlowCalculatorStrategy> strategies)
        {
            _map = strategies.ToDictionary(s => s.Kind);
        }

        public IFlowCalculatorStrategy Get(FlowKind kind) => _map[kind];
    }
}
