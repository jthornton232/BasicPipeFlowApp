class PipeflowError(Exception):
    """Base error for the wrapper."""

class RpcError(PipeflowError):
    def __init__(self, code: str, details: str):
        super().__init__(f"{code}: {details}")
        self.code = code
        self.details = details
