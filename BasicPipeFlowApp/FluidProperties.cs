using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class FluidProperties
    {
        public double PressureDrop { get; set; } = 1;
        public double Viscosity { get; set; } = 1;

        public FluidProperties() {}
        public FluidProperties(double pressureDrop, double viscosity)
        {
            PressureDrop = pressureDrop;
            Viscosity = viscosity;
        }
    }
}
