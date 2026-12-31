"""Compare FORM output with the committed reference at the recorded precision."""
import argparse
import csv
import math
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
KEYS = {"checks": 1, "response": 2, "motion": 3}


def compare(name, folder):
    with (ROOT/"Benchmarks"/name).open(encoding="utf-8-sig") as base, (folder/name).open(encoding="utf-8-sig") as test:
        a, b = csv.reader(base), csv.reader(test)
        header = next(a)
        if next(b, None) != header:
            raise ValueError(f"{name}: header mismatch")
        left, right = list(a), list(b)
    if len(left) != len(right):
        raise ValueError(f"{name}: expected {len(left)} rows, got {len(right)}")
    key = KEYS[Path(name).stem]
    maxima = {}
    changed = 0
    for i, (x, y) in enumerate(zip(left, right), 2):
        if x[:key] != y[:key] or len(y) != len(header):
            raise ValueError(f"{name}:{i}: missing or changed scenario, frame or column")
        changed += x != y
        for j in range(key, len(header)):
            if x[j] == y[j]:
                continue
            if "-" in (x[j], y[j]):
                raise ValueError(f"{name}:{i}: missing or unexpected measurement")
            delta = abs(float(y[j]) - float(x[j]))
            if not math.isfinite(delta):
                raise ValueError(f"{name}:{i}: nonfinite measurement")
            if j not in maxima or delta > maxima[j][0]:
                maxima[j] = (delta, x[:key])
    print(f"{name}: {changed}/{len(left)} rows differ")
    for j, (delta, where) in maxima.items():
        print(f"  {header[j]}: max absolute change {delta:.6g} at {','.join(where)}")
    return changed


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path, nargs="?", default=ROOT/"Examples/Unity/Screenshots/Studio")
    args = parser.parse_args()
    try:
        differences = sum(compare(stem+".csv", args.folder) for stem in KEYS)
    except (OSError, ValueError) as error:
        parser.error(str(error))
    raise SystemExit(int(differences != 0))
