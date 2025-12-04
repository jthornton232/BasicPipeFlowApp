using BasicPipeFlowApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp.Services
{
    public sealed class GeometryService : IGeometryService
    {
        public GeometryBuilder Build(GeometryParams p, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (p.X <= 0) throw new ArgumentOutOfRangeException(nameof(p.X), "X must be > 0.");
            if (p.Y <= 0) throw new ArgumentOutOfRangeException(nameof(p.Y), "Y must be > 0.");

            return new GeometryBuilder(p.X, p.Y);
        }
    }
}
