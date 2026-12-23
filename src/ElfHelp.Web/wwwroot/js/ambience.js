// What can be heard when nobody speaks: wind over the snow outdoors, and a crackling fire wherever one burns.

const LEVELS = { wind: 0.12, fire: 0.22 };
const FADE = 1.2;
/** The chance of a crackle starting at any one sample. */
const CRACKLES = 0.00014;

export class Ambience {
  /** @param {import('./sounds.js').SoundMaker} maker */
  constructor(maker) {
    this.maker = maker;
    this.levels = {};
  }

  /** @param {Record<string, boolean>} around which sounds belong here */
  surround(around) {
    const { context } = this.maker;
    for (const [name, isHere] of Object.entries(around)) {
      if (isHere || this.levels[name]) {
        this.levels[name] ??= this[name]();
        this.levels[name].gain.setTargetAtTime(isHere ? LEVELS[name] : 0, context.currentTime, FADE / 3);
      }
    }
  }

  /** Noise through a narrow filter that wanders up and down. */
  wind() {
    const { context } = this.maker;
    const level = this.maker.gain(0, this.maker.output);
    const filter = context.createBiquadFilter();
    Object.assign(filter, { type: 'bandpass' });
    filter.frequency.value = 420;
    filter.Q.value = 1.6;
    filter.connect(level);
    for (const [rate, reach] of [[0.07, 150], [0.19, 70]]) {
      const gust = context.createOscillator();
      gust.frequency.value = rate;
      gust.connect(this.maker.gain(reach, filter.frequency));
      gust.start();
    }
    this.loop(this.maker.hiss, filter);
    return level;
  }

  /** Now and then a spark snaps and dies away. */
  fire() {
    let snap = 0;
    const crackle = this.maker.makeNoise(() => {
      snap = Math.random() < CRACKLES ? 0.3 + Math.random() * 0.7 : snap * 0.993;
      return snap * (Math.random() * 2 - 1);
    });
    const level = this.maker.gain(0, this.maker.output);
    this.loop(crackle, level);
    return level;
  }

  loop(buffer, output) {
    const source = this.maker.context.createBufferSource();
    Object.assign(source, { buffer, loop: true });
    source.connect(output);
    source.start();
  }
}
