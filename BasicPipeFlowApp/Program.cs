
using BasicPipeFlowApp;

GeometryBuilder geo = new GeometryBuilder(10, 5);
MeshBuilder mesh = new MeshBuilder(10, 5, geo);
FluidProperties props = new FluidProperties(2, 0.5);

PipeFlowCalculator pipeFlow = new PipeFlowCalculator(mesh, props);
pipeFlow.computeFlow();

ProfileExporter exporter = new ProfileExporter(pipeFlow);
exporter.exportTextFile("output.csv");