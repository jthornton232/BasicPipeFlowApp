# PipeFlow

A laminar **pipe and channel flow solver** with a reusable C# core, a WPF UI, and a gRPC interface with a Python client.

The same computation engine is shared across:
- 🖥 **WPF MVVM desktop app**
- 🌐 **gRPC service**
- 🐍 **Python client SDK**

---

## Features

- Pipe and channel velocity profile computation  
- CSV export (unary or streaming)  
- Interactive WPF plotting  
- Remote execution via gRPC  
- Sync & async Python APIs  
- Clean separation of domain, services, and UI  

---

## Projects

```
BasicPipeFlowApp/      # Core domain + services
PipeFlow.UI/           # WPF MVVM desktop app
PipeFlow.Grpc/         # gRPC server
python/pipeflow_client # Python client package
```

---

## Run the WPF App

```bash
dotnet run --project PipeFlow.UI
```

---

## Run the gRPC Server

```bash
dotnet run --project PipeFlow.Grpc
```

Server listens on `localhost:50051`.

---

## Python Client

### Install (editable)

```bash
pip install -e .[dev]
python -m pipeflow.gen
```

### Example

```python
from pipeflow import Client, FlowRequest, GeometryParams, MeshParams, FluidParams, FlowKind

with Client("localhost:50051") as cli:
    req = FlowRequest(
        kind=FlowKind.PIPE,
        geometry=GeometryParams(x=10.0, y=0.05),
        mesh=MeshParams(nx=10, ny=101),
        fluid=FluidParams(pressure_drop=2000.0, viscosity=0.001),
    )
    csv = cli.compute_csv(req)
    open("profile.csv", "wb").write(csv)
```

---

## Tech Stack

- C# / .NET  
- WPF (MVVM)  
- gRPC / Protocol Buffers  
- Python (sync + asyncio)  

---

## Goals

- Single authoritative flow solver  
- UI- and language-agnostic core  
- Scalable local and remote execution  
