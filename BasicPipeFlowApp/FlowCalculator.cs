using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public abstract class FlowCalculator
    {
        private readonly MeshBuilder _mesh;
        private readonly FluidProperties _props;
        private List<double> velocity;
        private List<double> position;

        public MeshBuilder Mesh
        {
            get
            {
                return _mesh;
            }
        }

        public FluidProperties FluidProps
        {
            get
            {
                return _props;
            }
        }

        public List<double> Velocity
        {
            get
            {
                return velocity;
            }
        }
        public List<double> Position
        {
            get
            {
                return position;
            }
        }

        public FlowCalculator(MeshBuilder mesh, FluidProperties props)
        {
            _mesh = mesh;
            _props = props;
        }

        public void computeFlow()
        {
            position = computePositionVector();
            velocity = computeVelocityVector();
        }

        protected List<double> computePositionVector()
        {
            var yVec = new List<double>(Mesh.Ny);
            for (int i = 0; i < Mesh.Ny; i++)
            {
                yVec.Add(Mesh.Dy * i);
            }
            return yVec;
        }

        protected abstract List<double> computeVelocityVector();
    }
}
