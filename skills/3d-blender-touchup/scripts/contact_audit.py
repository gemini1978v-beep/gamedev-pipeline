"""Read-only Blender 5.3 audit. Run in a disposable background process, see references/contact-qa.md."""
import argparse
import hashlib
import json
import sys

import bpy
import numpy as np
from mathutils.bvhtree import BVHTree


def coords(mesh):
    a = np.empty(len(mesh.vertices) * 3, dtype=np.float32)
    mesh.vertices.foreach_get("co", a)
    return a.reshape(-1, 3).astype(float)


def islands(count, edges):
    parent = list(range(count))

    def root(i):
        while i != parent[i]:
            parent[i] = parent[parent[i]]
            i = parent[i]
        return i

    for i, j in edges.tolist():
        parent[root(i)] = root(j)
    parts = {}
    for i in range(count):
        parts.setdefault(root(i), []).append(i)
    return sorted(parts.values(), key=len, reverse=True)


def setup(obj):
    m = obj.data
    edges = np.array([tuple(e.vertices) for e in m.edges], dtype="<i4").reshape(-1, 2)
    rest = coords(m)
    parts = islands(len(rest), edges)
    labels = np.empty(len(rest), dtype=int)
    info = []
    for j, ids in enumerate(parts):
        labels[ids] = j
        info.append([j, len(ids), rest[ids].min(0).round(5).tolist(),
                     rest[ids].max(0).round(5).tolist()])
    signature = hashlib.sha256(rest.astype("<f4").tobytes() + edges.tobytes()).hexdigest()
    return rest, edges, labels, signature, info


def region(spec, obj, rest, labels):
    keep = np.ones(len(rest), bool)
    if "parts" in spec:
        keep &= np.isin(labels, spec["parts"])
    for axis, limits in spec.get("box", {}).items():
        v = rest[:, "xyz".index(axis)]
        keep &= (v >= limits[0]) & (v <= limits[1])
    if "groups" in spec:
        ids = {obj.vertex_groups[name].index for name in spec["groups"]}
        keep &= np.array([any(g.group in ids and g.weight >= spec.get("weight", .45)
                              for g in v.groups) for v in obj.data.vertices])
    if not keep.any():
        raise ValueError(f"Empty region {spec}")
    return keep


def audit(cfg):
    s = bpy.context.scene
    rig = s.objects[cfg["rig"]]
    action = rig.animation_data.action
    if not action or action.name != cfg["action"]:
        raise ValueError("Activate the requested Action on a COPY and check the NLA tracks")
    if any(not t.mute for t in rig.animation_data.nla_tracks):
        raise ValueError("Unexpected NLA mixing. Isolate the Action on a copy")
    start, end = cfg.get("frames", list(map(int, action.frame_range)))
    if not action.frame_range[0] <= start <= end <= action.frame_range[1]:
        raise ValueError("Bad frame range")
    scale = 1000 * s.unit_settings.scale_length
    floor = cfg["floor_z"]
    objects = {}
    masks = {}
    faces = {}
    for name, spec in cfg["regions"].items():
        key = spec["object"]
        obj = s.objects[key]
        if key not in objects:
            objects[key] = setup(obj)
        rest, edges, labels, signature, _ = objects[key]
        if signature != cfg["signatures"][key]:
            raise ValueError(f"Geometry changed for {key}. Reinspect and remap")
        mask = region(spec, obj, rest, labels)
        masks[name] = key, mask
        if "rigid" in spec and spec["rigid"]:
            if not np.any(mask[edges].all(1)):
                raise ValueError(f"No internal edges in {name}")
        if any(name in pair for pair in cfg.get("collisions", [])):
            faces[name] = [tuple(p.vertices) for p in obj.data.polygons
                           if all(mask[i] for i in p.vertices)]
            if not faces[name]:
                raise ValueError(f"No full faces in {name}")
    if not masks:
        raise ValueError("No regions")
    results = {n: [] for n in masks}
    hit_frames = {a + "/" + b: [] for a, b in cfg.get("collisions", [])}
    rigid = {}
    stretch = {}
    for key, (rest, edges, _, _, _) in objects.items():
        basis = rest @ np.array(s.objects[key].matrix_world)[:3, :3].T
        lengths = np.linalg.norm(basis[edges[:, 0]] - basis[edges[:, 1]], axis=1)
        stretch[key] = (lengths, np.zeros(len(edges)), np.full(len(edges), np.inf), np.zeros(len(edges), int), np.zeros(len(edges), int))
    tracks = cfg.get("motion", [])
    samples = {t["region"]: [] for t in tracks}
    previous = {}
    for f in range(start, end + 1):
        s.frame_set(f)
        dg = bpy.context.evaluated_depsgraph_get()
        positions = {}
        for key, (rest, edges, _, _, _) in objects.items():
            ev = s.objects[key].evaluated_get(dg)
            mesh = ev.data
            if len(mesh.vertices) != len(rest) or len(mesh.edges) != len(edges):
                raise ValueError(f"Topology changed at {key}, frame {f}")
            M = np.array(ev.matrix_world)
            pts = coords(mesh) @ M[:3, :3].T + M[:3, 3]
            if not np.isfinite(pts).all():
                raise ValueError(f"Nonfinite coordinates at {f}")
            positions[key] = pts
            L, hi, low, peak, trough = stretch[key]
            lengths = np.linalg.norm(pts[edges[:, 0]] - pts[edges[:, 1]], axis=1)
            ratio = np.divide(lengths, L, out=np.ones_like(L), where=L > 1e-9)
            peak[ratio > hi] = f
            trough[ratio < low] = f
            np.maximum(hi, ratio, out=hi)
            np.minimum(low, ratio, out=low)
            for name, (k, mask) in masks.items():
                if k != key:
                    continue
                results[name].append(float((pts[mask, 2].min() - floor) * scale))
                if cfg["regions"][name].get("rigid"):
                    err = np.abs(ratio[mask[edges].all(1)] - 1).max()
                    rigid[name] = max(rigid.get(name, 0.), float(err))
        for t in tracks:
            name = t["region"]
            if not start <= t["first"] < t["last"] <= end:
                raise ValueError(f"Invalid sample window {name}")
            if not t["first"] <= f <= t["last"]:
                continue
            k, mask = masks[name]
            pts = positions[k][mask]
            if t["mode"] == "roll":
                if f > t["first"]:
                    old = previous[name]
                    i = (pts[:, 2] + old[:, 2]).argmin()
                    samples[name].append(float(np.linalg.norm(pts[i, :2] - old[i, :2]) * scale))
                previous[name] = pts
            elif t["mode"] == "drop":
                samples[name].append((pts.mean(0) * scale).tolist())
            else:
                raise ValueError(t["mode"])
        trees = {n: BVHTree.FromPolygons(positions[masks[n][0]].tolist(), fs)
                 for n, fs in faces.items()}
        for a, b in cfg.get("collisions", []):
            if trees[a].overlap(trees[b]):
                hit_frames[a + "/" + b].append(f)
    issues = []
    for t in tracks:
        name = t["region"]
        x = np.array(samples[name])
        if t["mode"] == "roll":
            if max(x) > t["max_mm"]:
                issues.append([name, "slide", int(np.argmax(x)) + t["first"] + 1])
            if max(results[name][t["first"]-start:t["last"]-start+1]) > t["max_gap_mm"]:
                issues.append([name, "no support"])
        else:
            if np.linalg.norm(x[:, :2] - x[0, :2], axis=1).max() > t["max_mm"]:
                issues.append([name, "horizontal drift"])
            if (np.diff(x[:, 2]) >= 0).any() or (np.diff(x[:, 2], 2) > .01).any():
                issues.append([name, "not accelerating down"])
    for name, values in results.items():
        if min(values) < -cfg.get("epsilon_mm", .01):
            issues.append([name, "below", start + int(np.argmin(values))])
    for name, first, last, max_gap in cfg.get("contacts", []):
        if not start <= first <= last <= end:
            raise ValueError(f"Contact outside scan {name}")
        sample = results[name][first-start:last-start+1]
        if max(sample) > max_gap:
            issues.append([name, "gap", first + int(np.argmax(sample))])
    issues += [[n, "collision", fs[0]] for n, fs in hit_frames.items() if fs]
    issues += [[n, "rigid", v] for n, v in rigid.items() if v > cfg.get("rigid_error", .001)]
    stats = {k: {"max": float(h.max()), "min": float(l.min()),
                 "over_1.6": int((h > 1.6).sum()), "under_0.55": int((l < .55).sum()),
                 "zero_length": int((L <= 1e-9).sum()),
                 "worst_stretch": [int(peak[h.argmax()]), *objects[k][1][h.argmax()].tolist()],
                 "worst_crush": [int(trough[l.argmin()]), *objects[k][1][l.argmin()].tolist()]}
             for k, (L, h, l, peak, trough) in stretch.items() if len(h)}
    return dict(motion_mm=samples, action=action.name, frames=[start, end], heights_mm=results,
                collisions=hit_frames, rigid_error=rigid, edge_scan=stats, issues=issues)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--inspect", nargs="+")
    mode.add_argument("--config")
    parser.add_argument("--out", required=True)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    if not args.out.lower().endswith('.json'):
        parser.error('Use a fresh JSON path for the report')
    if args.inspect:
        report = {}
        for key in args.inspect:
            *_, signature, info = setup(bpy.context.scene.objects[key])
            report[key] = dict(signature=signature, parts=info)
    else:
        with open(args.config, encoding="utf-8-sig") as stream:
            report = audit(json.load(stream))
    with open(args.out, "x", encoding="utf-8") as stream:
        json.dump(report, stream, ensure_ascii=False, indent=2)
    print("Report", args.out)
    if report.get("issues"):
        raise RuntimeError(str(report["issues"]))
