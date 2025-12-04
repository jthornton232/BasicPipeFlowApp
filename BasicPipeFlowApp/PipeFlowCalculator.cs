using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class PipeFlowCalculator : FlowCalculator
    {
        public PipeFlowCalculator(MeshBuilder mesh, FluidProperties props) : base(mesh, props) { }

        protected override List<double> computeVelocityVector()
        {
            var uVec = new List<double>(Mesh.Ny);
            for (int i = 0; i < Mesh.Ny; i++)
            {
                double yVal = Position[i];
                double L = Mesh.Ny * Mesh.Dy;
                uVec.Add(FluidProps.PressureDrop * ( L * L - yVal * yVal) / (4 * FluidProps.Viscosity));
            }
            return uVec;
        }
    }
}
