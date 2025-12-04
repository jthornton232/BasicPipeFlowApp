# Python client for the C# PipeFlow gRPC server

This talks to your ASP.NET Core gRPC server on port **50051** (HTTP/2, plaintext).

## Setup
```bash
python -m venv .venv
# Windows: .venv\Scripts\activate
# macOS/Linux:
source .venv/bin/activate

pip install -r requirements.txt

# Generate Python stubs from the shared proto (flow.proto)
python -m grpc_tools.protoc -I . --python_out=. --grpc_python_out=. flow.proto
```

## Run
Make sure your **C# server** is running on the same machine (or set `PIPEFLOW_HOST` to host:port). Then:

```bash
python client_sync.py
# or
python client_async.py
```

## TLS (optional)
If you later enable TLS on the server, switch to a secure channel:

```python
import grpc, ssl
creds = grpc.ssl_channel_credentials(root_certificates=open("ca.pem","rb").read())
channel = grpc.secure_channel("your-host:50051", creds)
```

## Common errors
- `UNAVAILABLE: failed to connect` → server not running / wrong host:port / firewall
- `UNIMPLEMENTED` → server didn't map the service or endpoint
- `DEADLINE_EXCEEDED` → increase `timeout=...` in the call
