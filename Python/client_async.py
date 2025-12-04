# client_async.py
import os
import asyncio
import grpc

import flow_pb2
import flow_pb2_grpc

HOST = os.environ.get("PIPEFLOW_HOST", "localhost:50051")

async def main():
    async with grpc.aio.insecure_channel(HOST) as channel:
        flow_stub = flow_pb2_grpc.FlowServiceStub(channel)
        export_stub = flow_pb2_grpc.ExportServiceStub(channel)

        # Get input arguments for flow solver
        flow_req = flow_pb2.FlowRequest(
            kind=flow_pb2.CHANNEL,
            geometry=flow_pb2.GeometryParams(x=1, y=1),  # L=8 m, H=0.02 m
            mesh=flow_pb2.MeshParams(nx=10, ny=100),
            fluid=flow_pb2.FluidParams(pressure_drop=1, viscosity=1)
        )

        # Run flow solver
        try:
            flow_resp = await flow_stub.Compute(flow_req, timeout=5.0)
        except grpc.aio.AioRpcError as e:
            print(f"gRPC failed: {e.code().name} - {e.details()}")
            return

        # Print results
        print(f"Async: {len(flow_resp.position)} points, centerline={max(flow_resp.velocity):.6g} m/s")

        # Get input arguments for file exporter
        export_req = flow_pb2.ExportRequest(
            flow=flow_pb2.FlowResult(position=flow_resp.position, velocity=flow_resp.velocity),
            path="output.csv",
            include_header=True
        )

        # Run file exporter
        try:
            export_resp = await export_stub.Export(export_req, timeout=5.0)
        except grpc.aio.AioRpcError as e:
            print(f"gRPC failed: {e.code().name} - {e.details()}")
            return
        
        # Export file stream
        with open(export_req.path, "wb") as f:
            f.write(export_resp.data)
        print("Output to CSV")


if __name__ == "__main__":
    asyncio.run(main())
