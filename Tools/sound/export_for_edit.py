"""
export_for_edit.py <dump dir> <out dir> [steps|music|sfx|all] - the game's own sounds (-sfxdump: the clips exactly as the game makes them) laid
out for editing, at 44.1 kHz:
  ant footsteps walking, soft and dry ground (Game.cs's step cadence, Sfx.Step's loudness/pitch draws), and each step;
  the music of every nest (Music.Tick's sequencing: a chord every 8.5 s, felt-piano notes now and then, rarely a bell,
  in the nest's key), the bed of nest air on its own, and the other effects.
"""
import json
import math
import random
import sys
from pathlib import Path

import numpy as np
from scipy.io import wavfile
from scipy.signal import resample

sys.path.insert(0, str(Path.home() / 'Desktop/AntGarden/Tools/sound'))
from dsp import lufs_integrated, write_wav, SR  # noqa: E402  (SR = 44100, the game's Dsp.SR)

DUMP, OUT = Path(sys.argv[1]), Path(sys.argv[2])
cfg = json.loads((DUMP / 'levels.json').read_text())
mus = json.loads((DUMP / 'music.json').read_text())


def load(name):
    rate, x = wavfile.read(DUMP / f'{name}.wav')
    x = x.astype(np.float64)
    if x.dtype.kind == 'i' or np.abs(x).max() > 2:
        x /= 32768.0
    x = x.T if x.ndim == 2 else x[None, :]          # (channels, n)
    return rate, x


def at_rate(x, rate, pitch=1.0):
    """A clip played at `pitch` (AudioSource.pitch: faster and higher) through a 44.1 kHz output, band-limited."""
    n = int(round(x.shape[1] * SR / (rate * pitch)))
    return np.vstack([resample(c, n) for c in x])


def place(dst, src, start, gain=1.0, cut=None):
    i = int(round(start * SR))
    if i >= dst.shape[1]:
        return
    n = src.shape[1] if cut is None else min(src.shape[1], int(round(cut * SR)))
    n = min(n, dst.shape[1] - i)
    seg = src[:, :n] * gain
    if cut is not None and n < src.shape[1]:          # AudioSource.Stop: the voice cut (a 5 ms ramp, no click)
        r = min(n, int(0.005 * SR))
        seg[:, n - r:] *= np.linspace(1, 0, r)
    if seg.shape[0] == 1 and dst.shape[0] == 2:
        seg = np.vstack([seg[0], seg[0]])
    dst[:, i:i + n] += seg


def balance(x, p):
    """Unity's panStereo on a stereo clip: a balance."""
    return np.vstack([x[0] * (1 - p if p > 0 else 1), x[1] * (1 + p if p < 0 else 1)])


def loud_to(x, lufs, peak_db=-1.0):
    g = 10 ** ((lufs - lufs_integrated(x)) / 20)
    pk = np.abs(x).max() * g
    lim = 10 ** (peak_db / 20)
    if pk > lim:
        g *= lim / pk
    return x * g


def fade(x, fin, fout):
    a, b = int(fin * SR), int(fout * SR)
    if a:
        x[:, :a] *= np.linspace(0, 1, a)
    if b:
        x[:, -b:] *= np.linspace(1, 0, b) ** 2
    return x


# ---------------------------------------------------------------- footsteps

def walk(dry, seconds, seed, sprint=False):
    """Game.cs: a step for every 0.2 x (0.7..1.4) units walked (0.26 sprinting), one in seven or so skipped; Sfx.Step:
    never the same clip twice running, 0.55..1 loud (x1.2 sprinting), pitch 0.94..1.06. Walking at crawlSpeed 0.75."""
    r = random.Random(seed)
    clips = [load(f'step_{"dry" if dry else "soft"}_{i}') for i in range(8)]
    speed = 1.6 if sprint else 0.75
    y = np.zeros((2, int((seconds + 0.5) * SR)))
    t, run, nxt, last, fps = 0.3, 0.0, 0.0, -1, 60.0
    while t < seconds:
        run += speed / fps
        if run > nxt:
            run = 0.0
            nxt = (0.26 if sprint else 0.2) * (0.7 + 0.7 * r.random())
            if r.random() > 0.15:
                v = r.randrange(8) if last < 0 else r.randrange(7)     # Sfx.Pick
                if last >= 0 and v >= last:
                    v += 1
                last = v
                loud = (0.55 + 0.45 * r.random()) * (1.2 if sprint else 1.0)
                rate, c = clips[v]
                place(y, at_rate(c, rate, 0.94 + 0.12 * r.random()), t, loud)
        t += 1 / fps
    return y[:, :int(seconds * SR)]


# ---------------------------------------------------------------- music

def music(key_pitch, seconds, seed):
    """Music.Tick, step for step: pads (4 sources) and voices (8, the oldest reused and stopped), bus easing in."""
    r = random.Random(seed)
    rate = mus['rate']
    chords = [at_rate(load(f'music_chord_{i}')[1], rate, key_pitch) for i in range(4)]
    notes = {d: at_rate(load(f'music_note_{d}')[1], rate, key_pitch) for d in range(2, 10)}
    bells = [at_rate(load(f'music_bell_{d}')[1], rate, key_pitch) for d in (9, 10)]
    clip_len = lambda c: c.shape[1] / SR
    period, note_gain, bell_gain = mus['period'], mus['noteGain'], mus['bellGain']
    walk_steps, leap = [-2, -1, -1, 1, 1, 2], [-2, 2, 3]
    order = [0, 1, 2, 3]
    y = np.zeros((2, int((seconds + 30) * SR)))
    voices = [None] * 8            # (start, clip, gain, pan) of what each voice plays
    nv = 0
    events = []                     # voices' plays, cut when the voice is reused

    def voice(clip, gain, pan, now):
        nonlocal nv
        k = nv
        nv = (nv + 1) % 8
        if voices[k] is not None:
            s0, c0, g0, p0 = voices[k]
            events.append((s0, c0, g0, p0, now - s0))
        voices[k] = (now, clip, gain, pan)

    step = 0
    degree = 5
    next_chord, next_note, next_bell, second_at = 0.2, r.uniform(4, 6), r.uniform(18, 30), -1
    second_deg, second_vel = 0, 0.0
    now, dt = 0.0, 1 / 60
    while now < seconds:
        if now >= next_chord:
            place(y, chords[order[step % 4]], now, 1.0)      # pads: 4 sources, each finished when reused (8.5 s apart)
            step += 1
            if step % 4 == 0 and r.random() < 0.3:
                order[1], order[2] = order[2], order[1]
            next_chord += period
        if now >= next_note:
            degree = min(9, max(2, degree + r.choice(walk_steps)))
            vel = r.uniform(0.18, 0.3)
            voice(notes[degree], note_gain * vel / 0.24, r.uniform(-0.3, 0.3), now)
            if r.random() < 0.3:
                second_deg = min(9, max(2, degree + r.choice(leap)))
                second_vel = r.uniform(0.14, 0.22)
                second_at = now + r.uniform(0.35, 0.7)
            next_note = now + r.uniform(2.6, 5.4)
        if second_at > 0 and now >= second_at:
            voice(notes[second_deg], note_gain * second_vel / 0.24, r.uniform(-0.3, 0.3), now)
            second_at = -1
        if now >= next_bell:
            b = r.randrange(2)
            voice(bells[b], bell_gain, -0.25 if b == 0 else 0.25, now)
            next_bell = now + r.uniform(22, 40)
        now += dt
    for k in range(8):
        if voices[k] is not None:
            s0, c0, g0, p0 = voices[k]
            events.append((s0, c0, g0, p0, None))
    for s0, c0, g0, p0, cut in events:
        place(y, balance(c0, p0), s0, g0, cut)
    y = y[:, :int(seconds * SR)]
    t = np.arange(y.shape[1]) / SR
    y *= 1 - np.exp(-np.maximum(0, t - 0.2) / 2.5)           # the bus easing in (Music.Tick)
    return y * cfg['music']


def bed(seconds):
    rate, b = load('bed_nest')
    b = at_rate(b, rate)
    reps = int(math.ceil(seconds * SR / b.shape[1]))
    y = np.tile(b, reps)[:, :int(seconds * SR)]
    return y * cfg['ambience']


# ---------------------------------------------------------------- out

WORLDS = [  # colour, world, NestTheme id, key root (SoundSettings.nestKeys), key name
    ('红', '古蚁圣殿', 'red', 56, '降A调', ''), ('橙', '暖琥珀', 'orange', 63, '降E调', ''),
    ('黄', '蜜罐粮仓', 'yellow', 58, '降B调', '视频6_'), ('黄绿', '切叶蚁菌圃', 'chartreuse', 65, 'F调', ''),
    ('绿', '苔藓森林', 'green', 60, 'C调', '视频5_'), ('蓝', '蓝色真菌林', 'cyan', 62, 'D调', '视频1-4_'),
]

if __name__ == '__main__':
    what = sys.argv[3] if len(sys.argv) > 3 else 'all'
    steps_dir, bgm_dir, sfx_dir = OUT / '蚂蚁走路音效', OUT / '背景音乐BGM', OUT / '其他音效（可选）'
    for d in (steps_dir, steps_dir / '单步', bgm_dir, sfx_dir):
        d.mkdir(parents=True, exist_ok=True)
    report = []
    if what in ('all', 'steps'):
        for dry, label in ((False, '软地_蓝绿黄绿三个世界_视频1-5用'), (True, '干地_红橙黄三个世界_视频6用')):
            y = fade(walk(dry, 30, 7 if dry else 5), 0.0, 0.3)
            y = loud_to(y, -20, -3)
            f = steps_dir / f'蚂蚁走路_{label}_30秒.wav'
            write_wav(f, y)
            report.append(f'{f.name}: {lufs_integrated(y):.1f} LUFS, peak {20 * np.log10(np.abs(y).max()):.1f} dBFS')
            for i in range(8):
                rate, c = load(f'step_{"dry" if dry else "soft"}_{i}')
                c = at_rate(c, rate)
                c = c / np.abs(c).max() * 10 ** (-3 / 20)
                write_wav(steps_dir / '单步' / f'{"干地" if dry else "软地"}_单步_{i + 1}.wav', c[0])
    if what in ('all', 'music'):
        for col, name, nid, root, kname, used in WORLDS:
            p = 2 ** ((root - mus['refRoot']) / 12)
            y = music(p, 240, 100 + root)
            y = fade(y, 0.0, 6.0)
            y = loud_to(y, -18, -1)
            f = bgm_dir / f'{col}_{name}_BGM_{used}{kname}_4分钟.wav'
            write_wav(f, y)
            report.append(f'{f.name}: pitch {p:.3f}, {lufs_integrated(y):.1f} LUFS, peak {20 * np.log10(np.abs(y).max()):.1f} dBFS')
        y = fade(bed(240), 2.0, 6.0)
        y = loud_to(y, -24, -1)
        f = bgm_dir / '环境声_巢穴空气_六个世界相同_可垫在BGM下_4分钟.wav'
        write_wav(f, y)
        report.append(f'{f.name}: {lufs_integrated(y):.1f} LUFS')
    if what in ('all', 'sfx'):
        others = [('touch_0', '碰触角_打招呼_1'), ('touch_1', '碰触角_打招呼_2'), ('touch_2', '碰触角_打招呼_3'),
                  ('reply_0', '蚂蚁回应_说话时_1'), ('reply_1', '蚂蚁回应_说话时_2'), ('reply_2', '蚂蚁回应_说话时_3'),
                  ('gate', '穿过光门'), ('guide', '引路光'), ('map_open', '打开地图'), ('map_close', '收起地图')] + \
                 [(f'flare_{i}', f'植物亮起_{i + 1}') for i in range(3)]
        for src, label in others:
            rate, c = load(src)
            c = at_rate(c, rate)
            c = c / np.abs(c).max() * 10 ** (-3 / 20)
            write_wav(sfx_dir / f'{label}.wav', c if c.shape[0] == 2 else c[0])
    print('\n'.join(report))
