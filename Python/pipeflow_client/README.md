# pipeflow-client

A small, user-friendly Python wrapper over the `pipeflow.v1` gRPC service.

## Install (editable) and generate stubs

```bash
python -m venv .venv
# Windows: .venv\Scripts\activate
# macOS/Linux:
source .venv/bin/activate

pip install -e .[dev]
python -m pipeflow.gen
```
