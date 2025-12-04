using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class GeometryBuilder
    {
        public double X { get; set; } = 1;
        public double Y { get; set; } = 1;
        //public bool Cylinder { get; set; } = false;

        public GeometryBuilder() {}
        public GeometryBuilder(double x, double y)
        {
            X = x;
            Y = y;
        }
        //public GeometryBuilder(double x, double y, bool cylinder) : this(x, y)
        //{
        //    Cylinder = cylinder;
        //}
    }
}
