using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class ChannelFlowCalculator : FlowCalculator
    {
        public ChannelFlowCalculator(MeshBuilder mesh, FluidProperties props) : base(mesh, props) { }

        protected override List<double> computeVelocityVector()
        {
            var uVec = new List<double>(Mesh.Ny);
            for (int i = 0; i < Mesh.Ny; i++)
            {
                double yVal = Position[i];
                double L = Mesh.Ny * Mesh.Dy;
                uVec.Add(FluidProps.PressureDrop * (L * L - yVal * yVal ) / (2 * FluidProps.Viscosity));
            }
            return uVec;
        }
    }
}
