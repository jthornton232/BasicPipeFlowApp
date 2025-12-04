using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services
{
    public sealed class FluidPropertyService : IFluidPropertyService
    {
        public FluidProperties Create(FluidParams p, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            return new FluidProperties(p.PressureDrop, p.Viscosity);
        }
    }
}
