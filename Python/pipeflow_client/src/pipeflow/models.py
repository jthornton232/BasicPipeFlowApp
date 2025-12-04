from __future__ import annotations
from dataclasses import dataclass
from enum import Enum
from typing import Dict, List

class FlowKind(str, Enum):
    PIPE = "PIPE"
    CHANNEL = "CHANNEL"

@dataclass(frozen=True)
class GeometryParams:
    x: float
    y: float

@dataclass(frozen=True)
class MeshParams:
    nx: int
    ny: int

@dataclass(frozen=True)
class FluidParams:
    pressure_drop: float
    viscosity: float

@dataclass
class FlowRequest:
    kind: FlowKind
    geometry: GeometryParams
    mesh: MeshParams
    fluid: FluidParams

@dataclass
class FlowResponse:
    position: List[float]
    velocity: List[float]
    xmin: float
    xmax: float
    ymin: float
    ymax: float
    metrics: Dict[str, float]
