#!/usr/bin/env python3
"""touch_measure.py <label>=<-interactshots out folder> ...

How strongly an antenna's touch lights a particle nest, from InteractShots' 1_idle.png and 2_touched.png (same camera,
0.6 s or more apart). Motes drift and the floor ripples between the two frames, so each frame has light that goes up
in some places and down in others (about 0.005 of linear luminance each way). Only the NET change, touched minus idle,
averaged with its sign, is what the touch added. (11-14: the first version summed the brighter pixels only and was
mostly that noise; the amber session found it.)

Reference, blue v15 (11-13, touch_1113): net / scene 0.07, flare p99 0.89. Observations only: the nest sessions match
their touchGain / flareWhite to these.
"""
import sys
import numpy as np
from PIL import Image


def lum(path):
    a = np.asarray(Image.open(path).convert('RGB')).astype(np.float32) / 255.0
    a = np.where(a <= 0.04045, a / 12.92, ((a + 0.055) / 1.055) ** 2.4)
    return a @ np.array([0.2126, 0.7152, 0.0722], np.float32)


print('蓝色参考（11-13）：净增 / 场景 = 0.07，亮点 p99 = 0.89。旧版只算变亮的 0.19 大半是噪声，不要再用。')
print('| 组 | 场景亮度 | 变亮 | 变暗 | 净增 | 净增/场景 | 亮点 p99 |')
print('|---|---|---|---|---|---|---|')
for spec in sys.argv[1:]:
    label, folder = spec.split('=', 1)
    li, lt = lum(folder + '/1_idle.png'), lum(folder + '/2_touched.png')
    d = lt - li
    up = float(np.clip(d, 0, None).mean())
    down = float(np.clip(-d, 0, None).mean())
    net = float(d.mean())
    changed = d > 0.02
    peak = float(np.percentile(lt[changed], 99)) if changed.any() else 0.0
    print(f'| {label} | {li.mean():.4f} | {up:.4f} | {down:.4f} | {net:+.4f} | {net / li.mean():.2f} | {peak:.2f} |')
