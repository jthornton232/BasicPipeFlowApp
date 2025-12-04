using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPipeFlowApp
{
    public class ProfileExporter
    {
        public List<double> Position { get; }
        public List<double> Velocity { get; }

        public ProfileExporter(FlowCalculator flow)
        {
            Position = flow.Position;
            Velocity = flow.Velocity;
        }

        public ProfileExporter(List<double> position, List<double> velocity)
        {
            Position = position;
            Velocity = velocity;
        }

        public void exportTextFile(string filename, bool header=false)
        {
            using (var writer = new StreamWriter(filename))
            {
                exportTextWriter(writer, header);
            }
        }

        public void exportTextWriter(TextWriter writer, bool header=false)
        {
            if (header)
            {
                writer.WriteLine("Position, Velocity");
            }

            for (int i = 0; i < Position.Count; i++)
            {
                writer.WriteLine($"{Position[i]}, {Velocity[i]}");
            }
        }
    }
}
