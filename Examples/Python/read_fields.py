"""Read FORM displacement fields with the standard library and export a raw pose."""
import argparse
import math
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "Data/Resources"
FIELDS = ("zero", "right", "left", "up", "back", "front")


def load(field):
    """Return (positions, zero-based triangles) in torso coordinates, in metres."""
    with (DATA / "Torso.bytes").open("rb") as f:
        n, count, k = struct.unpack("<3i", f.read(12))
        if count % 3 or not 0 < k <= n or count <= 0:
            raise ValueError("Invalid torso header")
        vertices = list(struct.iter_unpack("<3f", f.read(n * 12)))
        faces = list(struct.iter_unpack("<3i", f.read(count * 4)))
        ids = struct.unpack(f"<{k}i", f.read(k * 4))
        if len(set(ids)) != k or min(ids) < 0 or max(ids) >= n:
            raise ValueError("Invalid active vertex IDs")
        if any(min(t) < 0 or max(t) >= n for t in faces):
            raise ValueError("Triangle outside vertex range")
        if f.seek(0, 2) != 12 + n*12 + count*4 + k*8 + (12 + 90*k)*12:
            raise ValueError("Unexpected Torso.bytes size")
    fields = (DATA / "GravityFields.bytes").read_bytes()
    if len(fields) != 6 * k * 12:
        raise ValueError("Gravity fields do not match active vertex count")
    if field != "standing":
        start = FIELDS.index(field) * k * 12
        offsets = struct.iter_unpack("<3f", fields[start:start+k*12])
        for idx, delta in zip(ids, offsets):
            vertices[idx] = tuple(a+b for a, b in zip(vertices[idx], delta))
    if not all(math.isfinite(x) for v in vertices for x in v):
        raise ValueError("Nonfinite vertex")
    return vertices, faces


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("field", choices=("standing", *FIELDS))
    cli.add_argument("--obj", type=Path, help="new file, right-handed coordinates")
    args = cli.parse_args()
    vertices, faces = load(args.field)
    print(args.field, len(vertices), "vertices,", len(faces), "triangles")
    if args.obj:
        with args.obj.open("x", encoding="ascii") as out:
            for x, y, z in vertices:
                out.write(f"v {x:.8f} {y:.8f} {-z:.8f}\n")
            for a, b, c in faces:
                out.write(f"f {a+1} {c+1} {b+1}\n")
