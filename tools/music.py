"""Original game soundtrack and interface sounds for Brinebell. Run with numpy."""
from pathlib import Path
import wave
import numpy as np

OUT = Path(__file__).resolve().parents[1] / "Assets/Resources/Sound"
OUT.mkdir(exist_ok=True, parents=True)
SR = 22050
TAU = np.pi * 2
RNG = np.random.default_rng(832)


def hz(note):
    p = "C D EF G A B".index(note[0]) + (1 if '#' in note else 0)
    return 440 * 2 ** ((p + 12 * (1 + int(note[-1])) - 69) / 12)


def write(name, x, peak, loop=False):
    y = x - x.mean()
    if not loop:
        y[:48] *= np.linspace(0, 1, 48)
        y[-300:] *= np.linspace(1, 0, 300)
    assert np.isfinite(y).all() and np.abs(y).max() > 0
    drive = .63 if loop else 1.05
    y = np.tanh(drive * y / np.abs(y).max()) * peak / np.tanh(drive)
    data = np.round(y * 32767).astype('<i2')
    with wave.open(str(OUT / (name + ".wav")), "wb") as w:
        w.setparams((1, 2, SR, 0, "NONE", "NONE"))
        w.writeframes(data.tobytes())
    print(f"{name:10s} {len(y) / SR:6.3f}s | rms {20*np.log10(np.std(y)):5.2f} dB | peak {np.max(np.abs(y)):.3f} | loop step {abs(y[0]-y[-1]):.6f}")


def noise(n, low, high):
    # Create soft filtered noise by shaping the power spectrum.
    spectrum = np.fft.rfft(RNG.standard_normal(n))
    f = np.fft.rfftfreq(n, 1 / SR)
    spectrum *= 1 / np.sqrt(1 + (f / high)**6) / np.sqrt(1 + (low / (1 + f))**4)
    y = np.fft.irfft(spectrum, n=n)
    return y / np.std(y)


def mix(buf, pos, y, gain=1):
    i = round(pos * SR) % len(buf)
    n = len(buf) - i
    buf[i:i+len(y)] += y[:n] * gain
    if len(y) > n:
        buf[:len(y)-n] += y[n:] * gain


def voice(kind, f, length, drift=0):
    t = np.arange(round(length * SR)) / SR
    phase = TAU * f * t
    end = np.minimum(1, (length-t) / min(0.135, length * 0.27))
    def env(attack, decay):
        return (1 - np.exp(-t / attack)) * np.exp(-t / decay) * end
    if kind == "guitar":
        # A soft nylon attack followed by the body resonance.
        phase += .0055 * TAU * f * .038 * (1-np.exp(-t/.038))
        y = np.sin(phase) * env(.003, .71)
        for harmonic, strength, decay in [(2,.40,.42), (3,.28,.37), (4,.095,.24), (5,.065,.19), (7,.025,.13)]:
            y += strength * np.sin(harmonic * phase * (1 + harmonic**2 * 0.000014) + drift * harmonic) * env(.002, decay)
        y += .055 * RNG.normal(size=len(t)) * env(.001, .009)
        y += .09 * (np.sin(196 * TAU * t) + np.sin(118 * TAU * t)) * env(.002,.035)
        return y
    if kind == "bass":
        return (np.sin(phase) + .27*np.sin(phase*2) + .13*np.sin(phase*3)) * env(.019, .62)
    if kind == "mallet":
        y = np.sin(phase) * env(.0029, .40)
        y += .12 * np.sin(phase*2.002) * env(.002,.17)
        y += .185 * np.sin(phase*3.989) * env(.001,.043)
        y += .055 * np.sin(phase*7.85) * env(.001,.024)
        return y
    if kind == "whistle":
        # Breath and a slight scoop, like a small wooden ocarina.
        phase += .3 * np.exp(-t/.025) + .17 * np.sin(TAU*4.8*t) * np.minimum(1, 2*t)
        y = np.sin(phase) + .12 * np.sin(phase*2) + .08 * np.sin(phase*3)
        y += .04 * noise(len(t), 1200, 2300)
        return y * env(.037,1.3)
    if kind == "bell":
        return (np.sin(phase) * env(.002,.48) + .34*np.sin(phase*2.01)*env(.001,.24) +
                .165*np.sin(phase*2.98)*env(.001,.18) + .055*np.sin(phase*4.05)*env(.001,.07))
    raise ValueError(kind)


def main_theme():
    # 'First ferry'. 32 bars, 4/4 in G. The last suspended dominant leads back to G.
    beat = 60 / 108
    track = np.zeros(32 * 4 * 12250)
    chords = {
        "G":  "G2 G3 B3 D4 A4", "D/F#": "F#2 A3 D4 F#4 A4",
        "Em": "E2 G3 B3 D4 E4", "C": "C3 G3 C4 D4 E4",
        "Am": "A2 G3 C4 E4 A4", "D": "D3 A3 C4 D4 F#4",
        "G6": "G2 D3 G3 B3 E4", "Ds": "D3 A3 D4 G4 A4",
        "G/B":"B2 G3 B3 D4 G4", "Bm": "B2 A3 B3 D4 F#4"
    }
    chart = (
        "G D/F# Em C Am D G6 Ds "
        "C G/B Am Em C G/B Am D "
        "G D/F# Em Bm C G/B Am D "
        "C D Bm Em Am D G6 Ds"
    ).split()
    # Each entry gives the eight quavers of one bar. '-' is a rest.
    tune = [
        "- - B4 - D5 - B4 A4", "A4 - - - F#4 - A4 -",
        "G4 - - B4 - D5 - E5", "D5 - C5 - - - - -",
        "- - E4 - G4 - B4 C5", "A4 - - - D4 - F#4 -",
        "G4 - B4 - A4 G4 - E4", "D4 - - - - - - -",
        "E5 - - - D5 - C5 -", "B4 - - - G4 - A4 B4",
        "C5 - E5 - - D5 - C5", "B4 - - - - - G4 -",
        "A4 - G4 - - E4 G4 -", "- B4 - - A4 - G4 -",
        "E4 - - - G4 - B4 C5", "A4 - - - - - D5 -",
        "B4 - - - D5 - B4 A4", "A4 - - - F#4 - D4 -",
        "G4 - - B4 - D5 - E5", "F#5 - D5 - - B4 - -",
        "C5 - - - B4 A4 - G4", "D4 - G4 - B4 - - -",
        "A4 - - C5 E5 - D5 C5", "A4 - - - - - - -",
        "G4 - E4 G4 - - A4 -", "F#4 - - A4 D5 - C5 -",
        "B4 - - - A4 - F#4 -", "G4 - - - - - - B4",
        "C5 - B4 - A4 - G4 -", "F#4 - A4 - - D4 - E4",
        "G4 - - - B4 - A4 G4", "D4 - - - - - - -",
    ]

    def played(inst, note, at, volume, length):
        f = hz(note) * RNG.uniform(.9991, 1.0009)
        t = at * beat + RNG.uniform(-.006, .006)
        if at % 1 == .5: t += .015
        mix(track, t, voice(inst, f, length, RNG.uniform(-.27,.27)), volume*RNG.uniform(.92,1.04))

    for bar, chord in enumerate(chart):
        base = bar * 4
        notes = chords[chord].split()
        # Alternate a rising pattern with a more syncopated reply.
        figures = [
            [(0,1,.29),(.5,2,.19),(1,3,.18),(1.5,2,.13),(2,1,.18),(2.5,3,.16),(3.5,2,.14)],
            [(0,1,.24),(.5,2,.15),(1,3,.20),(1.5,4,.13),(2.5,3,.16),(3,2,.15)],
            [(0,1,.25),(.5,2,.18),(1.5,3,.17),(2,1,.18),(2.5,4,.14),(3,3,.17),(3.5,2,.13)],
            [(0,1,.25),(.5,3,.14),(1,4,.15),(2,2,.17),(2.5,3,.12)],
        ]
        for t, n, vol in figures[bar%4]:
            if bar in (7,15,23,31) and t >= 2.5: continue
            played('guitar', notes[n], base+t, vol, 1.44)
        played('bass', notes[0], base, .35, 1.64)
        if bar%4!=3:
            played('bass', notes[0], base+2.5, .15, .66)
        if 8 <= bar < 29:
            # A quiet brush of the strings on the afterbeats.
            for off in [1,3] if bar%4!=3 else [1]:
                for n in range(1,4):
                    played("guitar",notes[n],base+off+.018*n,.082,.30)
            for step in (0,1,2,3):
                t = np.arange(2450)/SR
                brush = noise(len(t),2700,5400)*np.sin(np.pi*t/t[-1])**2
                mix(track,beat*(base+step+.5),brush,.008 if step%2 else .0045)
        # Alternate a wooden mallet and breathy wind instrument.
        phrase = tune[bar].split()
        assert len(phrase)==8
        for step,note in enumerate(phrase):
            if note=='-': continue
            at = base+step/2
            gap = next((i-step for i in range(step+1,8) if phrase[i]!='-'),8-step)
            flute = bar in (8,9,10,11,20,21,24,25,26,27)
            vol = .34 if step%2 else .42
            if flute:
                played('whistle',note,at,vol*.74,min(.92, gap*beat*.49))
                if step==0: played('mallet',note,at,vol*.35,.8)
            else:
                played('mallet',note,at,vol,min(1.37,.78+gap*.16))
            if step==0 and bar in (6,8,14,16,19,24,30):
                played("bell",note[:-1]+str(int(note[-1])+1),at,.071,1.8)
    # Early reflections. Modular delay lets the reverb wrap across the loop.
    dry = track.copy()
    for dt, gain in [(0.019,.104),(.034,.083),(.053,.065),(.094,.052),(.158,.033),(.31,.038),(.422,.058)]:
        track += np.roll(dry, int(SR*dt)) * gain
    t = np.arange(len(track))/len(track)
    breeze = noise(len(t),285,1150)
    track += (.0036+.0022*np.sin(TAU*t*11)+.0015*np.sin(TAU*t*7)) * breeze
    write("seaside",track,.66, True)


def sound_fx():
    def clip(seconds):
        return np.zeros(round(seconds*SR))

    def drop(f, duration=.11, bend=.6, softness=.008):
        t = np.arange(round(SR*duration))/SR
        env = (1-np.exp(-t/softness))*np.exp(-5*t/duration)
        return np.sin(TAU*f*(t+bend*t*t/duration))*env

    def rustle(duration,low,high):
        t = np.arange(round(SR*duration))/SR
        return noise(len(t),low,high)*np.maximum(0,np.sin(np.pi*t/t[-1]))**.8

    x=clip(.62)
    mix(x,0,drop(295,.18,1.0,.003),.85)
    for i, note in enumerate(["G4","B4","D5"]):
        mix(x,i*.077,voice("mallet",hz(note),.43),.53-i*.025)
    write("pick",x,.68)

    x=clip(.82)
    mix(x,.015,rustle(.60,1700,5500),.048)
    mix(x,0,rustle(.50,600,2050),.041)
    for t in RNG.uniform(.025,.55,36):
        mix(x,t,drop(RNG.uniform(450,1650),RNG.uniform(.05,.13),.42),RNG.uniform(.06,.215))
    for t,n in [(.09,460),(.22,630),(.37,515),(.51,710),(.63,555)]:
        mix(x,t,drop(n,.165,.35,.004),.26)
    write("water",x,.59)

    x=clip(.31)
    mix(x,0,voice("mallet",hz("D5"),.16),.52)
    mix(x,.073,voice("mallet",hz("G5"),.23),.44)
    write("talk",x,.55)

    x=clip(.135)
    mix(x,0,drop(585,.123,.14,.001),.32)
    mix(x,.002,rustle(.02,950,3000),.023)
    write("select",x,.46)

    x=clip(2.26)
    for i, note in enumerate(["G4","B4","D5","G5","B5"]):
        pos = [0,.122,.256,.431,.641][i]
        mix(x,pos,voice("bell",hz(note),1.6),.42 if i<4 else .26)
        mix(x,pos+.034,voice("mallet",hz(note)/2,.89),.22)
    write("chime",x,.72)

    x=clip(.315)
    mix(x,.003,rustle(.108,490,2400),.133)
    mix(x,.061,rustle(.143,190,1150),.062)
    mix(x,.056,drop(209,.212,-.28,.0015),.72)
    mix(x,.15,drop(388,.146,.1,.0015),.317)
    write("seed",x,.57)


if __name__=="__main__":
    main_theme()
    sound_fx()
