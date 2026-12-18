"""Blender background only. Export all 5 gameplay clips (Idle, Walk, Hit, Attack, Death) to Tiefling_Game.fbx without saving the .blend."""
import bpy
from pathlib import Path
import sys

if not bpy.app.background:
    raise RuntimeError("Run on a background copy")

out_fbx = Path(sys.argv[sys.argv.index('--') + 1]).resolve()
out_fbx.parent.mkdir(parents=True, exist_ok=True)

a = bpy.data.objects['Tiefling_Armature']
ad = a.animation_data
ad.action = None

name_map = {
    'CLIP_Idle': 'Idle',
    'CLIP_Walk': 'Walk',
    'CLIP_Hit': 'Hit',
    'CLIP_Slash_v4_Step': 'Attack',
    'CLIP_Death': 'Death',
}

found = []
for tr in list(ad.nla_tracks):
    if tr.name not in name_map:
        ad.nla_tracks.remove(tr)
        continue
    tr.mute = False
    st = tr.strips[0]
    st.name = name_map[tr.name]
    st.extrapolation = 'NOTHING'
    found.append((st.name, st.action_frame_start, st.action_frame_end))

assert len(found) == 5, f"Expected 5 clips, got {found}"
print("EXPORTING 5 CLIPS:", found)

bpy.ops.object.select_all(action='DESELECT')
for o in [a] + list(a.children_recursive):
    o.select_set(True)
bpy.context.view_layer.objects.active = a

res = bpy.ops.export_scene.fbx(
    filepath=str(out_fbx),
    use_selection=True,
    object_types={'ARMATURE', 'MESH'},
    apply_scale_options='FBX_SCALE_ALL',
    axis_forward='-Z',
    axis_up='Y',
    bake_space_transform=False,
    add_leaf_bones=False,
    use_armature_deform_only=False,
    use_triangles=True,
    bake_anim=True,
    bake_anim_use_all_bones=True,
    bake_anim_use_nla_strips=True,
    bake_anim_use_all_actions=False,
    bake_anim_force_startend_keying=True,
    bake_anim_step=0.125,
    bake_anim_simplify_factor=0,
    path_mode='AUTO',
    embed_textures=False,
)
print("FBX EXPORT RESULT:", res, "SIZE:", out_fbx.stat().st_size)
