from __future__ import annotations
import os, sys, asyncio
from typing import Optional

import grpc
from grpc import aio

from .models import FlowRequest, FlowResponse, FlowKind
from .exceptions import RpcError

try:
    from ._stubs import flow_pb2, flow_pb2_grpc
except Exception as e:
    raise ImportError("Stubs not found. Run: python -m pipeflow.gen") from e

def _to_proto(req: FlowRequest) -> "flow_pb2.FlowRequest":
    kind = flow_pb2.FLOW_KIND_UNSPECIFIED
    if req.kind == FlowKind.PIPE: kind = flow_pb2.PIPE
    elif req.kind == FlowKind.CHANNEL: kind = flow_pb2.CHANNEL
    return flow_pb2.FlowRequest(
        kind=kind,
        geometry=flow_pb2.GeometryParams(x=req.geometry.x, y=req.geometry.y),
        mesh=flow_pb2.MeshParams(nx=req.mesh.nx, ny=req.mesh.ny),
        fluid=flow_pb2.FluidParams(pressure_drop=req.fluid.pressure_drop, viscosity=req.fluid.viscosity),
    )

def _from_proto(resp: "flow_pb2.FlowResponse") -> FlowResponse:
    return FlowResponse(
        position=list(resp.position),
        velocity=list(resp.velocity),
        xmin=resp.xmin, xmax=resp.xmax, ymin=resp.ymin, ymax=resp.ymax,
        metrics=dict(resp.metrics),
    )

class AioClient:
    def __init__(self, host: str = "localhost:50051", *, max_receive_bytes: int = 16 * 1024 * 1024):
        self._host = host
        self._opts = [('grpc.max_receive_message_length', max_receive_bytes)]
        self._channel: Optional[aio.Channel] = None
        self._stub: Optional["flow_pb2_grpc.FlowServiceStub"] = None

    async def __aenter__(self) -> "AioClient":
        await self.open(); return self

    async def __aexit__(self, exc_type, exc, tb):
        await self.close()

    async def open(self):
        if self._channel is None:
            self._channel = aio.insecure_channel(self._host, options=self._opts)
            self._stub = flow_pb2_grpc.FlowServiceStub(self._channel)

    async def close(self):
        if self._channel is not None:
            await self._channel.close()
            self._channel = None
            self._stub = None

    async def compute(self, req: FlowRequest, *, timeout: float = 5.0) -> FlowResponse:
        await self.open(); assert self._stub is not None
        try:
            resp = await self._stub.Compute(_to_proto(req), timeout=timeout)
        except aio.AioRpcError as e:
            raise RpcError(e.code().name, e.details()) from e
        return _from_proto(resp)

    async def compute_csv(self, req: FlowRequest, *, include_header: bool = True, timeout: float = 10.0) -> bytes:
        await self.open(); assert self._stub is not None
        try:
            resp = await self._stub.ComputeCsv(
                flow_pb2.ComputeExportRequest(
                    request=_to_proto(req),
                    export=flow_pb2.ExportOptions(include_header=include_header, filename="profile.csv"),
                ),
                timeout=timeout
            )
            return bytes(resp.data)
        except aio.AioRpcError as e:
            if e.code().name == "UNIMPLEMENTED":
                raise RpcError("UNIMPLEMENTED", "Server does not implement ComputeCsv. Try compute_csv_stream().") from e
            raise RpcError(e.code().name, e.details()) from e

    async def compute_csv_stream(self, req: FlowRequest, *, include_header: bool = True, out_path: str = "profile.csv") -> str:
        await self.open(); assert self._stub is not None
        call = self._stub.ComputeCsvStream(
            flow_pb2.ComputeExportRequest(
                request=_to_proto(req),
                export=flow_pb2.ExportOptions(include_header=include_header, filename=os.path.basename(out_path)),
            )
        )
        try:
            with open(out_path, "wb") as f:
                async for chunk in call:
                    f.write(chunk.data)
            code = await call.code()
            if code is not grpc.StatusCode.OK:
                details = await call.details()
                raise RpcError(code.name, details)
            return out_path
        except aio.AioRpcError as e:
            if e.code().name == "UNIMPLEMENTED":
                raise RpcError("UNIMPLEMENTED", "Server does not implement ComputeCsvStream. Try compute_csv().") from e
            raise RpcError(e.code().name, e.details()) from e
