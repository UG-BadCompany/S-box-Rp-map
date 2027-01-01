"""Own sounds for the rooms of the map: arcade, casino, night club Fuse, Freight Room. Everything is calculated here, no recordings, so it may be published.
Needs numpy, which Blender brings:   python blender_run.py make_sounds.py        writes Assets/sounds/ironvale/*.wav. Loops are built on a circle, so they join without a click.
Place them with room_sound.cs."""
import json, wave, sys
from pathlib import Path
import numpy as np
SR = 32000; OUT = Path(__file__).resolve().parent.parent / "ironvale_county" / "Assets" / "sounds" / "ironvale"; OUT.mkdir(parents=True, exist_ok=True)
rng = np.random.default_rng(31)
R = lambda a, b: rng.uniform(a, b)
T = lambda d: np.arange(int(d * SR)) / SR
hz = lambda n: 440 * 2 ** ((n - 69) / 12)   # midi note


def add(buf, s, t, g=1.0):
    i = int(t * SR) % len(buf); idx = (i + np.arange(len(s))) % len(buf); np.add.at(buf, idx, s * g)


def band(s, lo, hi, soft=.25):   # circular band pass
    F = np.fft.rfft(s); f = np.fft.rfftfreq(len(s), 1 / SR) + 1e-3
    F *= 1 / (1 + (lo / f) ** (2 / soft)) if lo else 1; F *= 1 / (1 + (f / hi) ** (2 / soft)) if hi else 1
    return np.fft.irfft(F, len(s))


def room(s, sec=1.2, wet=.35, dark=3500):   # circular reverb
    n = len(s); ir = rng.normal(size=min(n, int(sec * SR))) * np.exp(-6.9 * np.arange(min(n, int(sec * SR))) / (sec * SR)); ir = np.pad(ir, (0, n - len(ir))); ir = band(ir, 120, dark); ir /= np.sqrt((ir ** 2).sum()) + 1e-9
    return s * (1 - wet) + np.fft.irfft(np.fft.rfft(s) * np.fft.rfft(ir), n) * wet


def save(name, s, peak=.8):
    s = s - s.mean(); s = np.tanh(s / (np.abs(s).max() + 1e-9) * 1.25) ; s = s / np.abs(s).max() * peak
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((s * 32767).astype("<i2").tobytes())
    m = OUT / f"{name}.wav.meta"; loops = name.startswith(("arcade_machines", "casino_slots", "casino_lounge", "club_", "bar_band", "crowd_"))
    if not m.exists(): m.write_text(json.dumps({"loop": loops, "start": 0, "end": 0, "compress": True, "bitrate": 160}, indent=2), "utf-8")
    print(f"{name}: {len(s) / SR:.2f} s, loudness {20 * np.log10(np.sqrt((s ** 2).mean()) + 1e-9):.1f} dB", flush=True)


def short(name, s, peak=.8, tail=.35, wet=.22):
    s = np.pad(s, (0, int(tail * SR))); s = room(np.pad(s, (0, int(.5 * SR))), .5, wet)[:len(s)]; k = int(.03 * SR); s[-k:] *= np.linspace(1, 0, k); save(name, s, peak)


def env(n, a=.005, r=None):
    e = np.ones(n); k = max(1, int(a * SR)); e[:k] = np.linspace(0, 1, k)[:n]
    return e * (np.exp(-np.arange(n) / SR * r) if r else 1)


def square(f, d, duty=.5, r=6): t = T(d); return (((t * f) % 1 < duty) * 2. - 1) * env(len(t), .003, r)
def sine(f, d, r=6): t = T(d); return np.sin(2 * np.pi * f * t) * env(len(t), .003, r)
def bell(f, d, r=4, ratio=3.5, ix=2.2): t = T(d); return np.sin(2 * np.pi * f * t + ix * np.exp(-t * 9) * np.sin(2 * np.pi * f * ratio * t)) * env(len(t), .002, r)
def sweep(f0, f1, d, r=5): t = T(d); f = f0 * (f1 / f0) ** (t / d); return ((np.cumsum(f) / SR % 1 < .5) * 2. - 1) * env(len(t), .003, r)
def hiss(d, lo, hi, r): s = rng.normal(size=int(d * SR) + 2000); s = band(s, lo, hi)[1000:1000 + int(d * SR)]; return s / (np.abs(s).max() + 1e-9) * env(len(s), .001, r)


def pluck(f, d, bright=.5):   # string
    n = int(SR / f); b = rng.uniform(-1, 1, n); b = np.convolve(b, np.ones(max(1, int((1 - bright) * 8))) / max(1, int((1 - bright) * 8)), "same"); out = []
    for _ in range(int(d * SR / n) + 1): out.append(b); b = .996 * .5 * (b + np.roll(b, 1))
    s = np.concatenate(out)[:int(d * SR)]; k = int(.02 * SR); s[-k:] *= np.linspace(1, 0, k); return s


VOWELS = [(730, 1090, 2440), (530, 1840, 2480), (400, 1920, 2550), (570, 840, 2410), (440, 1020, 2240), (640, 1190, 2390)]


def syllable(f0, d, vowel, glide=1.0):
    t = T(d); f = f0 * glide ** (t / d) * (1 + .012 * np.sin(2 * np.pi * 5.2 * t)); ph = 2 * np.pi * np.cumsum(f) / SR; s = np.zeros(len(t))
    for k in range(1, int(3300 / f0)):
        a = sum(g / (1 + ((k * f0 - c) / w) ** 2) for c, w, g in zip(vowel, (80, 110, 160), (1, .55, .25))) / k ** .35; s += a * np.sin(k * ph + k)
    return s * np.sin(np.pi * np.minimum(1, t / d)) ** .7


def crowd(sec, voices, dark=2400):   # many people talking, too far to understand
    b = np.zeros(int(sec * SR))
    for v in range(voices):
        f0 = R(95, 140) if v % 2 else R(170, 235); g = R(.3, 1); t = R(0, 2)
        while t < sec:
            for _ in range(rng.integers(3, 12)):
                d = R(.09, .26); add(b, syllable(f0 * R(.85, 1.25), d, VOWELS[rng.integers(6)], R(.85, 1.1)), t, g)
                if R(0, 1) < .45: add(b, hiss(R(.03, .07), 2200, 6000, 20), t + d, g * .12)
                t += d + R(.0, .05)
            t += R(.5, 2.8)
    return room(band(b, 140, dark), 1.4, .5, 2600)


def norm(s, g=1.): return s / np.sqrt((s ** 2).mean() + 1e-12) * g
def loop(sec): return np.zeros(int(round(sec * SR)))


# ---- arcade: three groups of machines, each with its own tunes, shots and jingles
SCALES = [[0, 3, 5, 7, 10, 12, 15], [0, 2, 4, 7, 9, 12, 16], [0, 2, 3, 7, 8, 12, 14]]


def machines(k):
    sec = 24.; b = loop(sec)
    for m in range(4):
        beats = [48, 56, 64, 52][(m + k) % 4]; step = sec / beats / 2; sc = SCALES[(m + k) % 3]; root = [57, 62, 65, 60][(m * 2 + k) % 4]; g = [.5, .34, .26, .2][m]; pat = rng.integers(0, 7, 16); on = rng.uniform(size=16) < .72; start = R(0, sec); play = R(.45, .75) * sec
        for i in range(int(play / step)):
            if on[i % 16]: add(b, square(hz(root + 12 + sc[pat[i % 16]]), step * .9, [.5, .25, .125][m % 3], 9), start + i * step, g * .5)
            if i % 4 == 0: add(b, square(hz(root - 12 + [0, 0, 5, 7][i // 16 % 4]), step * 1.8, .5, 5), start + i * step, g * .6)
            if i % 4 == 2: add(b, hiss(.05, 3000, 9000, 60), start + i * step, g * .4)
    for _ in range(22):
        t = R(0, sec); g = R(.08, .3); w = rng.integers(6)
        if w == 0: [add(b, sweep(R(1500, 2600), R(200, 500), .16, 8), t + i * .13, g) for i in range(rng.integers(2, 6))]
        elif w == 1: add(b, square(hz(83), .08, .5, 2), t, g); add(b, square(hz(88), .5, .5, 6), t + .08, g)
        elif w == 2: add(b, hiss(.7, 60, 1400, 5), t, g * 1.5)
        elif w == 3: [add(b, square(hz(72 + n), .09, .25, 6), t + i * .07, g) for i, n in enumerate([0, 4, 7, 12, 16, 19, 24])]
        elif w == 4: [add(b, square(hz(76 - n * 2), .14, .5, 5), t + i * .13, g * .8) for i, n in enumerate(range(6))]
        else: [add(b, bell(hz(84 + n), .5, 6), t + i * .1, g) for i, n in enumerate([0, 7, 4, 12])]
    save(f"arcade_machines_{k + 1}", room(band(b, 120, 6500), .7, .28), .7)


def tray(n, sec, lo=2600, hi=5200):   # coins into a metal tray
    s = np.zeros(int((sec + .5) * SR))
    for _ in range(n): f = R(lo, hi); add(s, sum(np.sin(2 * np.pi * f * q * T(.22)) * env(int(.22 * SR), .0005, R(18, 34)) for q in (1, 1.51, 2.27)), R(0, 1) ** .8 * sec, R(.3, 1))
    return s


def casino():
    sec = 32.; b = loop(sec); chord = [60, 64, 67, 72, 76, 79, 84]
    for m in range(9):   # slot machines, all tuned to C as in a real hall
        t = R(0, sec); end = t + R(16, 30); g = R(.12, .5)
        while t < end:
            n = rng.integers(5, 16); st = R(.09, .17); up = rng.integers(0, 3)
            for i in range(n): add(b, bell(hz(chord[(i if up == 0 else -i if up == 1 else int(rng.integers(7))) % 7] + 12), .7, 5, 3.01, 1.4), t + i * st, g)
            t += n * st + R(.4, 1.6)
            for i in range(14): add(b, hiss(.02, 900, 3800, 120), t + i * .055, g * .5)
            for i in range(3): add(b, hiss(.05, 200, 1600, 50), t + .85 + i * .28, g * 1.1)
            t += R(1.6, 3.4)
    for _ in range(5): add(b, tray(26, 1.6), R(0, sec), R(.05, .12))
    save("casino_slots", room(band(b, 180, 7000), 1.3, .35), .7)


def lounge():
    bt = .6; bars = 16; b = loop(bars * 4 * bt); prog = [(62, (0, 3, 7, 10, 14)), (55, (0, 4, 10, 14, 21)), (60, (0, 4, 7, 11, 14)), (57, (0, 4, 10, 13, 19)), (65, (0, 4, 7, 11, 14)), (58, (0, 4, 10, 14, 18)), (64, (0, 3, 7, 10, 14)), (57, (0, 4, 10, 13, 20))]
    for bar in range(bars):
        r, ch = prog[bar % 8]; t0 = bar * 4 * bt
        for q in ((0, 2.66) if bar % 2 else (.0, 1.66)):
            for n in ch[1:]: add(b, bell(hz(r + n if r + n < 78 else r + n - 12), 2.0, 1.7, 1.0, .9), t0 + q * bt + R(0, .015), .13)
        for q, n in enumerate((0, ch[1], 7, ch[3] - 12 + 1)): add(b, band(pluck(hz(r - 24 + n if r - 24 + n > 28 else r - 12 + n), .62, .2), 0, 700), t0 + q * bt, .75)
        for q in range(4): add(b, hiss(.32, 1800, 6500, 9), t0 + q * bt, .035); add(b, hiss(.1, 5000, 9000, 40), t0 + (q + .66) * bt, .03 if q % 2 else 0)
        if bar % 4 != 3:
            for q in (R(0, 1), 1.66, 2.66, 3.33): add(b, bell(hz(r + 12 + ch[rng.integers(1, 5)] % 12), 1.1, 3, 1.0, 1.5), t0 + q * bt, .15)
    save("casino_lounge", room(band(b, 45, 7000), 1.1, .25), .7)


def club():
    bt = 60 / 124; bars = 32; b = loop(bars * 4 * bt); duck = np.ones(len(b)); music = loop(bars * 4 * bt); roots = [45, 45, 41, 43]
    t = T(.34); kick = np.sin(2 * np.pi * (48 * t + 9 * (1 - np.exp(-t * 32)))) * np.exp(-t * 9); clap = hiss(.22, 900, 6500, 22)
    for i in range(bars * 4):
        t0 = i * bt; bar = i // 4; r = roots[bar % 4]; quiet = 16 <= bar < 20
        if not quiet or bar == 19 and i % 2 == 0:
            add(b, kick, t0, 1.0); n = int(.3 * SR); j = int(t0 * SR); idx = (j + np.arange(n)) % len(b); duck[idx] = np.minimum(duck[idx], np.linspace(.15, 1, n))
        if i % 2 and not quiet: add(b, clap, t0, .33)
        add(b, hiss(.09, 6000, 12000, 38), t0 + bt / 2, .22 if not quiet else .1)
        if bar >= 8: [add(b, hiss(.03, 7000, 13000, 90), t0 + q * bt / 4, .09) for q in range(4)]
        if not quiet:
            for q in (.5, .75): tt = T(bt * .24); add(music, np.tanh(2.2 * np.sin(2 * np.pi * hz(r - 12 + (12 if q > .7 and i % 4 == 3 else 0)) * tt)) * env(len(tt), .004, 4), t0 + q * bt, .5)
        if bar >= 4:
            for q in ((0.75,) if i % 2 else (.5,)):
                tt = T(.42)
                for n in (0, 3, 7, 10) if r != 41 else (0, 4, 7, 11): f = hz(r + 24 + n); add(music, sum(((tt * f * dt) % 1 * 2 - 1) for dt in (1, 1.006, .994)) * env(len(tt), .004, 7), t0 + q * bt, .055)
        if bar >= 12:
            for q in range(4): add(music, square(hz(r + 36 + [0, 7, 10, 12, 15, 12, 10, 7][(i * 4 + q) % 8]), bt * .22, .25, 14), t0 + q * bt / 4, .07 if not quiet else .11)
    music = room(band(music, 40, 5200), 1.0, .22) * duck; s = b + music; save("club_music", s, .82); save("club_muffled", band(s, 0, 170, .5), .8)


def band_blues():
    bt = 60 / 108; bars = 24; b = loop(bars * 4 * bt); form = [45, 45, 45, 45, 50, 50, 45, 45, 52, 50, 45, 52]; pent = [57, 60, 62, 63, 64, 67, 69, 72, 74, 76]; dirt = lambda s, g: np.tanh(s * g) * .5; at = 4
    for bar in range(bars):
        r = form[bar % 12]; t0 = bar * 4 * bt
        for q in range(4):
            for o in (0, .66):
                n = [7, 7, 9, 9, 10, 9, 7, 7][q * 2 + (o > 0)]; add(b, dirt(pluck(hz(r), .3, .5) + pluck(hz(r + n), .3, .5), 1.6), t0 + (q + o) * bt, .34 if o == 0 else .24)
                add(b, hiss(.1, 5000, 11000, 34), t0 + (q + o) * bt, .12 if o == 0 else .07)
            add(b, band(pluck(hz(r - 12 + [0, 4, 7, 9][q]), .55, .25), 0, 600), t0 + q * bt, .8)
            if q % 2: add(b, hiss(.2, 250, 5000, 20), t0 + q * bt, .3)
            else: tt = T(.22); add(b, np.sin(2 * np.pi * (55 * tt + 5 * (1 - np.exp(-tt * 40)))) * np.exp(-tt * 14), t0 + q * bt, .8)
        if bar % 4 != 3:   # guitar answers
            t = t0 + rng.choice([0, .66, 1]) * bt
            while t < t0 + 3.6 * bt: at = int(np.clip(at + rng.integers(-2, 3), 0, 9)); d = rng.choice([.33, .66, 1., .34]) * bt; add(b, dirt(pluck(hz(pent[at] + 12), d + .25, .75), 3.2), t, .32); t += d
    save("bar_band", room(band(b, 45, 7500), .9, .24), .75)


# ---- single sounds
def singles():
    s = np.zeros(int(.8 * SR)); add(s, square(hz(83), .08, .5, 2), 0, .5); add(s, square(hz(88), .55, .5, 6), .08, .5); short("arcade_coin", s, .55)
    short("arcade_tokens", tray(40, 1.7), .6)
    s = np.zeros(int(1.6 * SR)); [add(s, hiss(.03, 700, 5200, 60), i * .062, R(.6, 1)) for i in range(24)]; short("arcade_tickets", s, .5)
    for i in range(2): s = np.zeros(int(1.4 * SR)); t = 0; [(add(s, hiss(.05, 500, 3200, 60) + np.pad(sine(R(900, 1300), .05, 70), 0), t + j * R(.14, .34), R(.5, 1))) for j in range(4 + i)]; short(f"arcade_puck_{i + 1}", s, .6)
    s = np.zeros(int(1.5 * SR)); [add(s, hiss(.018, 1200, 4500, 130), i * R(.085, .1), R(.5, 1)) for i in range(15)]; short("arcade_buttons", s, .45)
    s = np.zeros(int(1.9 * SR)); [add(s, square(hz(67 + n), .2, .25, 4), i * .11, .5) for i, n in enumerate([0, 4, 7, 12, 7, 12, 16, 19, 24, 19, 24])]; short("arcade_win", s, .5)
    for i in range(3):   # clay chips
        s = np.zeros(int(1.1 * SR)); t = 0
        for j in range([3, 7, 12][i]): add(s, hiss(.03, 2400, 7500, 85) + sine(R(3100, 4300), .03, 90) * .5, t, R(.5, 1)); t += R(.03, .1)
        short(f"casino_chips_{i + 1}", s, .5)
    s = np.zeros(int(1.6 * SR)); [add(s, hiss(.02, 1500, 7000, 100), .02 + i * .017 + (.7 if i > 26 else 0), .6 + .4 * np.sin(i)) for i in range(54)]; short("casino_shuffle", s, .42)
    s = np.zeros(int(2.8 * SR)); [add(s, bell(hz(n), .9, 4, 3.01, 1.6), i * .1, .5) for i, n in enumerate([72, 76, 79, 84, 79, 84, 88, 84, 88, 91, 96, 91, 96])]; add(s, tray(50, 1.7), .7, .16); short("casino_win", s, .55)
    s = np.zeros(int(1.9 * SR))   # a table cheers
    for v in range(11): f0 = R(120, 190) if v % 2 else R(230, 330); d = R(.7, 1.2); add(s, syllable(f0, d, VOWELS[rng.integers(0, 2)], R(1.15, 1.45)), R(0, .25), R(.5, 1))
    for _ in range(40): add(s, hiss(.03, 700, 3600, 70), R(.35, 1.5), R(.3, .9) * 2)
    short("casino_cheer", s, .5, .5, .4)
    for i in range(2): s = np.zeros(int(.7 * SR)); [add(s, sine(f * R(.98, 1.02), .5, 9), i * .09, .4) for f in (2350, 3920, 5480)]; short(f"bar_glass_{i + 1}", s, .4)
    for i in range(2):   # pool balls
        s = np.zeros(int(1.3 * SR)); [add(s, sine(R(2300, 2900), .035, 110) + hiss(.035, 1500, 6000, 130) * .5, 0 if j == 0 else R(.05, .7), 1 if j == 0 else R(.2, .5)) for j in range([2, 7][i])]; short(f"bar_pool_{i + 1}", s, .5)
    s = np.zeros(int(.4 * SR)); add(s, hiss(.05, 150, 1500, 45), 0, 1); short("bar_dart", s, .4)


if __name__ == "__main__":
    for k in range(3): machines(k)
    casino(); lounge(); club(); band_blues(); singles()
    save("crowd_busy", crowd(28., 26), .7); save("crowd_low", crowd(24., 11, 1900), .6)
