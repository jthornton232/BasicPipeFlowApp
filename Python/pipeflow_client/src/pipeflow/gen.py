# Compile protos into pipeflow._stubs using grpc_tools.protoc
import os, sys, pathlib, subprocess

def main():
    here = pathlib.Path(__file__).resolve().parent
    root = here.parent.parent  # .../src
    protos_dir = root.parent / "protos"
    proto = protos_dir / "flow.proto"
    out = here / "_stubs"
    out.mkdir(parents=True, exist_ok=True)

    cmd = [sys.executable, "-m", "grpc_tools.protoc",
           "-I", str(protos_dir),
           f"--python_out={out}",
           f"--grpc_python_out={out}",
           str(proto)]
    print("Running:", " ".join(cmd))
    subprocess.check_call(cmd)
    (out / "__init__.py").write_text("# generated stubs here\n")
    print("Generated stubs in", out)

if __name__ == "__main__":
    try:
        import grpc_tools  # noqa
    except ImportError:
        print("grpcio-tools is required. Install with: pip install grpcio-tools", file=sys.stderr)
        raise SystemExit(1)
    main()
