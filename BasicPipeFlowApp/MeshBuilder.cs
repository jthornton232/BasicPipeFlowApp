using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class MeshBuilder
    {
        public int Nx { get; set; }
        public int Ny { get; set; }
        public double Dx { get; set; }
        public double Dy { get; set; }

        public MeshBuilder(int nx, int ny, GeometryBuilder geo)
        {
            Nx = nx;
            Ny = ny;
            Dx = geo.X / Nx;
            Dy = geo.Y / Ny;
        }

    }
}
