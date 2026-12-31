"""Render the signed tip displacement measured during two scripted releases."""
import csv
from pathlib import Path

root = Path(__file__).resolve().parents[1]
with (root / "Screenshots/Studio/response.csv").open(encoding="utf-8-sig") as f:
    rows = list(csv.DictReader(f))

def text(x, y, label, size=16, fill="#546379", anchor="start", weight=500):
    return (f'<text x="{x}" y="{y}" fill="{fill}" text-anchor="{anchor}" '
            f'font-size="{size}" font-weight="{weight}">{label}</text>')

svg = ['<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1080 315" width="1080" height="315">',
       '<title>FORM | Pressure release, tip displacement in mm over time in ms</title>',
       '<rect width="1080" height="315" fill="#f5f8fc" rx="12"/>',
       '<g font-family="Segoe UI, Microsoft YaHei, sans-serif">']
for origin, name, label, color in [(0, "Press", "球压", "#ae500b"), (540, "Glass", "板压", "#05736d")]:
    pts = {int(r["frame"]):float(r["tipZmm"]) for r in rows if r["test"] == name}
    if sorted(pts) != list(range(-36,60)):
        raise ValueError("Wait for the full FORM regression run to finish.")
    # Frame -1 is the last loaded state. Frame 0 is the first integration step.
    def x(ms): return origin + 69 + (ms+100)*.716
    def y(mm): return 197 - mm*2.46
    svg += [text(origin+26,40,label,23,color,weight=700),
            text(origin+97,40,"前端位移  /  mm",16),
            text(origin+502,40,"释放后  /  ms",15,anchor="end")]
    for mm in [-20, 0, 20, 40]:
        line = "#9dacc0" if not mm else "#dbe3ee"
        svg += [text(origin+51,y(mm)+5,mm,14,anchor="end"),
                f'<path d="M{x(-100)} {y(mm)} H{x(500)}" stroke="{line}" />']
    for ms in [0,100,200,300,400,500]:
        svg.append(text(x(ms),278,ms,15,anchor="middle"))
    svg.append(f'<path d="M{x(0)} 57 V249" stroke="#778799" stroke-dasharray="4 4"/>')
    svg.append(text(x(0)+16,77,"撤离",15))
    path = " ".join(f"{x((n+1)*1000/60):.2f},{y(pts[n]):.2f}" for n in range(-7,30))
    svg.append(f'<polyline points="{path}" fill="none" stroke="{color}" stroke-linejoin="round" stroke-width="3.5"/>')
    n = min(range(30),key=pts.get)
    t = x((n+1)*1000/60)
    svg += [f'<circle cx="{t}" cy="{y(pts[n])}" r="5" fill="{color}"/>',
            text(t+15,y(pts[n])+7,f"{pts[n]:.1f} mm",17,color,weight=700)]
svg.append('<path d="M540 23 V291" stroke="#d7e0ed"/></g></svg>')
(root/"Docs/release.svg").write_text("\n".join(svg)+"\n",encoding="utf-8",newline="\n")
