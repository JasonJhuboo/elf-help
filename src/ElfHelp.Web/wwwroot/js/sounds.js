// The recipes for every effect, and the maker that turns a recipe into sound.
// A recipe is a list of notes: a tone that slides from one pitch to another, or a "rush" of noise through a sliding filter.

const HISS_SECONDS = 5;

export class SoundMaker {
  /** @param {BaseAudioContext} context @param {AudioNode} output */
  constructor(context, output) {
    this.context = context;
    this.output = output;
  }

  gain(value, output) {
    const node = this.context.createGain();
    node.gain.value = value;
    node.connect(output);
    return node;
  }

  /** Plays a whole recipe, a little higher or lower if asked. */
  play(recipe, pitch = 1) {
    recipe.forEach(part => {
      const tuned = { ...part, from: part.from * pitch, to: (part.to ?? part.from) * pitch };
      return part.rush ? this.rush(tuned) : this.note(tuned);
    });
  }

  note({ from, to = from, at = 0, seconds, level, shape = 'sine', output = this.output }) {
    const begin = this.context.currentTime + at;
    const source = this.context.createOscillator();
    source.type = shape;
    source.frequency.setValueAtTime(from, begin);
    source.frequency.exponentialRampToValueAtTime(to, begin + seconds);
    const envelope = this.gain(0, output);
    envelope.gain.setValueAtTime(0, begin);
    envelope.gain.linearRampToValueAtTime(level, begin + Math.min(0.012, seconds * 0.2));
    envelope.gain.exponentialRampToValueAtTime(0.0008, begin + seconds);
    source.connect(envelope);
    source.start(begin);
    source.stop(begin + seconds + 0.02);
  }

  /** A breath of noise through a filter that slides: whooshes, thumps and crackles. */
  rush({ rush, from, to = from, at = 0, seconds, level }) {
    const begin = this.context.currentTime + at;
    const source = this.context.createBufferSource();
    source.buffer = this.hiss;
    const filter = this.context.createBiquadFilter();
    filter.type = rush;
    filter.frequency.setValueAtTime(from, begin);
    filter.frequency.exponentialRampToValueAtTime(to, begin + seconds);
    const envelope = this.gain(0, this.output);
    envelope.gain.setValueAtTime(0, begin);
    envelope.gain.linearRampToValueAtTime(level, begin + Math.min(0.02, seconds * 0.3));
    envelope.gain.exponentialRampToValueAtTime(0.0008, begin + seconds);
    source.connect(filter).connect(envelope);
    source.start(begin, Math.random(), seconds + 0.05);
  }

  /** Plain noise, made once. */
  get hiss() {
    this.noise ??= this.makeNoise(() => Math.random() * 2 - 1);
    return this.noise;
  }

  /** @param {() => number} sample */
  makeNoise(sample) {
    const buffer = this.context.createBuffer(1, this.context.sampleRate * HISS_SECONDS, this.context.sampleRate);
    const samples = buffer.getChannelData(0);
    for (let index = 0; index < samples.length; index++) {
      samples[index] = sample();
    }
    return buffer;
  }
}

export const chime = (pitches, gap, seconds, level) => pitches.flatMap((from, index) => [
  { from, at: index * gap, seconds, level },
  { from: from * 2.01, at: index * gap, seconds: seconds * 0.6, level: level * 0.3 },
]);

/** E, F sharp, G sharp, B and C sharp: the key of the forest music, which plays the same tune. */
export const MOONBELLS = [659.26, 739.99, 830.61, 987.77, 1108.73];

const crackle = Array.from({ length: 9 }, (_, index) => ({ rush: 'highpass', from: 4200, at: 0.28 + index * 0.075 + (index % 3) * 0.02, seconds: 0.035, level: 0.07 }));

/** A rising call, then everybody holds the last chord. */
const fanfare = [
  ...[[493.88, 0], [493.88, 0.16], [493.88, 0.32], [739.99, 0.48], [659.26, 0.8], [739.99, 0.96]].map(([from, at]) => ({ from, at, seconds: 0.3, level: 0.16, shape: 'sawtooth' })),
  ...[493.88, 622.25, 739.99, 987.77].map(from => ({ from, at: 1.2, seconds: 1.7, level: 0.1, shape: 'sawtooth' })),
  ...chime([987.77, 1244.5, 1479.98, 1975.53], 0.09, 1.3, 0.16).map(note => ({ ...note, at: note.at + 1.2 })),
];

/** The names match SoundEffect in the rules, plus those the pictures play themselves. */
export const EFFECTS = {
  tap: [{ from: 620, to: 420, seconds: 0.07, level: 0.25, shape: 'triangle' }],
  place: [{ from: 240, to: 110, seconds: 0.12, level: 0.5, shape: 'triangle' }, { from: 1250, to: 900, seconds: 0.05, level: 0.12 }],
  bonk: [{ from: 190, to: 85, seconds: 0.22, level: 0.6, shape: 'triangle' }],
  clue: chime([784, 988, 1319], 0.1, 0.7, 0.28),
  fanfare,
  chapterend: [...chime([587, 740, 880], 0.13, 0.5, 0.24), ...chime([1175, 1480], 0.02, 1.4, 0.2).map(part => ({ ...part, at: part.at + 0.42 }))],
  page: [{ rush: 'bandpass', from: 1500, to: 3600, seconds: 0.16, level: 0.55 }, { rush: 'bandpass', from: 3000, to: 1300, at: 0.12, seconds: 0.12, level: 0.38 }],
  travel: [{ rush: 'bandpass', from: 380, to: 1300, seconds: 0.4, level: 0.3 }, ...chime([1319, 1760], 0.09, 0.4, 0.07)],
  jingle: Array.from({ length: 10 }, (_, index) => chime([index % 2 ? 2350 : 2093, 3136], 0.02, 0.16, index % 2 ? 0.05 : 0.09).map(part => ({ ...part, at: part.at + index * 0.14 }))).flat(),
  rocket: [{ from: 520, to: 1500, seconds: 0.55, level: 0.035 }, { rush: 'bandpass', from: 700, to: 2600, seconds: 0.55, level: 0.06 }],
  burst: [{ rush: 'lowpass', from: 900, to: 90, seconds: 0.5, level: 0.42 }, ...crackle],
  solved: chime([523, 659, 784, 1047, 1319], 0.11, 0.9, 0.28),
};

/** One footfall on each kind of ground. */
export const FOOTSTEPS = {
  snow: [{ rush: 'bandpass', from: 1500, to: 800, seconds: 0.09, level: 0.34 }, { rush: 'bandpass', from: 2600, to: 1700, at: 0.03, seconds: 0.05, level: 0.15 }],
  ice: [{ rush: 'highpass', from: 2600, to: 4800, seconds: 0.34, level: 0.05 }],
  wood: [{ from: 210, to: 120, seconds: 0.06, level: 0.16, shape: 'triangle' }],
  stone: [{ from: 340, to: 210, seconds: 0.045, level: 0.17, shape: 'triangle' }, { rush: 'bandpass', from: 1800, to: 1100, seconds: 0.04, level: 0.09 }],
};
