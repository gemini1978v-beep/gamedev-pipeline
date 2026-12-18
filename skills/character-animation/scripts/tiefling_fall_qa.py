"""Extra checks for the v4 studio fall. Run in background, never save."""
from pathlib import Path
import json
import sys
import bpy
import numpy as np
from mathutils.bvhtree import BVHTree

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here))
sys.dont_write_bytecode = True
from contact_audit import setup, region, coords

cfg = json.loads((here.parent / 'references/tiefling-death.json').read_text(encoding='utf-8-sig'))
scene = bpy.context.scene
rig = scene.objects[cfg['rig']]
ad = rig.animation_data
ad.action = bpy.data.actions[cfg['action']]
strip = ad.nla_tracks['CLIP_Death'].strips[0]
assert strip.action == ad.action and all(t.mute for t in ad.nla_tracks)
assert tuple(ad.action.frame_range) == (1, 62)
assert (strip.frame_start, strip.frame_end, strip.scale) == (1, 62, 1)
assert scene.render.fps / scene.render.fps_base == 24
scale = scene.unit_settings.scale_length * 1000
faces = {}
for name in ('plate', 'shield'):
    spec = cfg['regions'][name]
    obj = scene.objects[spec['object']]
    rest, edges, labels, signature, _ = setup(obj)
    assert signature == cfg['signatures'][obj.name], 'Remap changed geometry'
    mask = region(spec, obj, rest, labels)
    polygons = [tuple(p.vertices) for p in obj.data.polygons if all(mask[i] for i in p.vertices)]
    assert polygons
    faces[name] = obj, polygons

heads = []
lowest = float('inf')
for tick in range(46 * 8, 54 * 8 + 1):
    scene.frame_set(tick // 8, subframe=tick % 8 / 8)
    dg = bpy.context.evaluated_depsgraph_get()
    if tick % 8 == 0 and tick <= 53 * 8:
        r = rig.evaluated_get(dg)
        heads.append(np.array(r.matrix_world @ r.pose.bones['mixamorig:Head'].head) * scale)
    trees = {}
    for name, (obj, polygons) in faces.items():
        ev = obj.evaluated_get(dg)
        mat = np.array(ev.matrix_world)
        points = coords(ev.data) @ mat[:3, :3].T + mat[:3, 3]
        gap = (points[:, 2].min() - cfg['floor_z']) * scale
        lowest = min(lowest, gap)
        assert gap >= -0.01, (name, tick / 8, gap)
        trees[name] = BVHTree.FromPolygons(points.tolist(), polygons)
    assert not trees['shield'].overlap(trees['plate']), ('shield/plate', tick / 8)

delta = np.diff(heads, axis=0)
steps = np.linalg.norm(delta, axis=1)
print('Head travel mm', steps.round(2), 'min gap mm', lowest)
assert np.all(delta[:, 2] < 0) and np.all(np.diff(steps) > 0)
assert np.all(np.abs(steps - [60, 69, 81, 93, 103, 120, 132]) < 3), 'Review timing'
print('Fall QA passed')
