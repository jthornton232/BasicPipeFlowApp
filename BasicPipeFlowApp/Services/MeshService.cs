using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services
{
    public sealed class MeshService : IMeshService
    {
        public MeshBuilder Build(MeshParams p, GeometryBuilder geo, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (p.Nx <= 0) throw new ArgumentOutOfRangeException(nameof(p.Nx), "Nx must be > 0.");
            if (p.Ny <= 0) throw new ArgumentOutOfRangeException(nameof(p.Ny), "Ny must be > 0.");

            return new MeshBuilder(p.Nx, p.Ny, geo);
        }
    }
}
