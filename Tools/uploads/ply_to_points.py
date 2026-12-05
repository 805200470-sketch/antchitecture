"""A 3D Gaussian splat (.ply) as the game reads a visitor's thing made of points (Uploads.cs, make "points"): <out>.points,
and a picture of it for its card (<out>_card.png, front view, see-through ground).

    python3 Tools/uploads/ply_to_points.py <splat.ply> <out base path> [--up=-y] [--turn 270] [--opacity 0.3] [--count 200000]

The splat's centres become the points, in their own colours (the zeroth spherical-harmonic term), each one's normal its
flattest axis (turned away from the middle) and its density from its size (a large splat stands for more surface).
--up names the splat's own axis that is up (generators often put it at -y), --turn turns it about up so its front
faces +z (the way, in the game), --opacity leaves out the see-through ones. A model's handedness (glTF's x turned round,
as glb_to_mesh.py does) is kept. 11-27: a test before the show of a teammate's splats; Uploads.cs normalises the size.

.points ("AGP1", little endian): count (int), surface area (float, in the splat's units), then per point its position,
normal (3 floats each) and density (float), then per point its colour (4 bytes, alpha 0).
"""
import argparse
import struct

import numpy as np
from PIL import Image

C0 = 0.28209479177387814

ap = argparse.ArgumentParser()
ap.add_argument('ply')
ap.add_argument('out')
ap.add_argument('--up', default='-y', choices=['x', '-x', 'y', '-y', 'z', '-z'])
ap.add_argument('--turn', type=float, default=0.0)
ap.add_argument('--opacity', type=float, default=0.3)
ap.add_argument('--count', type=int, default=200000)
args = ap.parse_args()

# ---------------------------------------------------------------- read
raw = open(args.ply, 'rb').read()
end = raw.index(b'end_header\n') + len(b'end_header\n')
header = raw[:end].decode('ascii', 'replace').splitlines()
assert header[0] == 'ply' and 'binary_little_endian' in header[1], 'a binary little-endian PLY'
count, props = 0, []
for line in header:
    w = line.split()
    if w[:2] == ['element', 'vertex']:
        count = int(w[2])
    elif w[:1] == ['property']:
        assert w[1] in ('float', 'float32'), f'float properties only ({line})'
        props.append(w[2])
a = np.frombuffer(raw[end:end + count * 4 * len(props)], np.float32).reshape(count, len(props))
col = {n: a[:, i] for i, n in enumerate(props)}
pos = np.stack([col['x'], col['y'], col['z']], 1).astype(np.float64)
rgb = np.clip(0.5 + C0 * np.stack([col['f_dc_0'], col['f_dc_1'], col['f_dc_2']], 1), 0, 1)
opacity = 1 / (1 + np.exp(-col['opacity']))
scale = np.exp(np.stack([col['scale_0'], col['scale_1'], col['scale_2']], 1))
quat = np.stack([col['rot_0'], col['rot_1'], col['rot_2'], col['rot_3']], 1).astype(np.float64)   # w, x, y, z
quat /= np.maximum(1e-12, np.linalg.norm(quat, axis=1, keepdims=True))

# ---------------------------------------------------------------- keep
keep = opacity >= args.opacity
mid = np.median(pos[keep], axis=0)
far = np.linalg.norm(pos - mid, axis=1)
keep &= far <= np.percentile(far[keep], 99.7)   # (lone specks drifting off it)
pos, rgb, scale, quat = pos[keep], rgb[keep], scale[keep], quat[keep]

# normals: each splat's flattest axis, turned away from the middle
w, x, y, z = quat.T
R = np.stack([
    np.stack([1 - 2 * (y * y + z * z), 2 * (x * y - w * z), 2 * (x * z + w * y)], 1),
    np.stack([2 * (x * y + w * z), 1 - 2 * (x * x + z * z), 2 * (y * z - w * x)], 1),
    np.stack([2 * (x * z - w * y), 2 * (y * z + w * x), 1 - 2 * (x * x + y * y)], 1)], 1)   # rows
thin = np.argmin(scale, axis=1)
nrm = R[np.arange(len(R)), :, thin]
nrm *= np.where(np.sum(nrm * (pos - mid), axis=1) < 0, -1.0, 1.0)[:, None]

# ---------------------------------------------------------------- turn into the game's axes
up_axis = {'x': 0, '-x': 0, 'y': 1, '-y': 1, 'z': 2, '-z': 2}[args.up]
sign = -1.0 if args.up.startswith('-') else 1.0


def to_game(v):
    v = v.copy()
    if up_axis != 1:   # up onto y (a turn, not a mirror)
        o = [0, 1, 2]
        o[1], o[up_axis] = o[up_axis], o[1]
        v = v[:, o]
        v[:, 2] = -v[:, 2]
    v[:, 1] *= sign
    if sign < 0:
        v[:, 2] = -v[:, 2]   # (up turned over by a half turn about x, not mirrored)
    v[:, 0] = -v[:, 0]       # (right- to left-handed, as glb_to_mesh.py)
    t = np.radians(args.turn)
    c, s = np.cos(t), np.sin(t)
    return np.stack([c * v[:, 0] + s * v[:, 2], v[:, 1], -s * v[:, 0] + c * v[:, 2]], 1)


pos, nrm = to_game(pos), to_game(nrm)

# ---------------------------------------------------------------- how many, how dense
# in random order: the game takes a thing's first points for its coarse set (ParticleLook), and a splat's file keeps
# them in space order (an octree's): taken in file order, the coarse set was one corner of it (11-27: the thing unseen)
rng = np.random.default_rng(902)
pick = rng.permutation(len(pos))[:min(args.count, len(pos))]
big = np.sort(scale, axis=1)[:, 1:]                       # its two larger axes
disc = np.pi * big[:, 0] * big[:, 1]
dens = np.clip(np.median(disc) / np.maximum(disc, 1e-12), 0.07, 15.0)
# the surface's area: the cells of a fine grid its points fall in, each a cell's face
lo, hi = pos.min(0), pos.max(0)
cell = (hi - lo).max() / 160.0
cells = np.unique(np.floor((pos - lo) / cell).astype(np.int64), axis=0)
area = float(len(cells) * cell * cell)

pos, nrm, dens, rgb8 = pos[pick], nrm[pick], dens[pick], (rgb[pick] * 255 + 0.5).astype(np.uint8)
n = len(pos)
with open(args.out + '.points', 'wb') as f:
    f.write(b'AGP1')
    f.write(struct.pack('<if', n, area))
    f.write(np.concatenate([pos, nrm, dens[:, None]], 1).astype('<f4').tobytes())
    f.write(np.concatenate([rgb8, np.zeros((n, 1), np.uint8)], 1).tobytes())
print(f'{count} splats, {int(keep.sum())} kept (opacity >= {args.opacity}), {n} points written; '
      f'size {np.round(hi - lo, 3).tolist()} (up {args.up}, turned {args.turn:g}); surface {area:.3f}')

# ---------------------------------------------------------------- its card's picture: from the front, the nearest on top
N, pad = 900, 0.06
span = (hi - lo)[[0, 1]].max() * (1 + 2 * pad)
cx, cy = (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2
img = np.zeros((N, N, 4), np.uint8)
u = (0.5 - (pos[:, 0] - cx) / span) * (N - 1)               # (seen from the way, +z, in the game's left-handed axes: +x is to the left)
v = (0.5 - (pos[:, 1] - cy) / span) * (N - 1)
order = np.argsort(pos[:, 2])                              # the camera on +z: the largest z drawn last
shade = np.clip(0.55 + 0.45 * nrm[:, 2], 0.35, 1.0)[:, None]
for du in (0, 1):
    for dv in (0, 1):
        iu = np.clip(u[order].astype(int) + du, 0, N - 1)
        iv = np.clip(v[order].astype(int) + dv, 0, N - 1)
        img[iv, iu, :3] = np.clip(rgb8[order] * shade[order], 0, 255).astype(np.uint8)
        img[iv, iu, 3] = 255
Image.fromarray(img, 'RGBA').save(args.out + '_card.png')
