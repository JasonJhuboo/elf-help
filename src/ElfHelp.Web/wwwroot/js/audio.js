// All the game's sound: looping music that crossfades, and effects and mumbled voices made on the spot.
// Browsers stay silent until the first tap or key press, so this listens for one and wakes the sound then.
import { VOICES, syllables } from './mumbles.js';

const MANIFEST = 'audio/music/music-manifest.json';
const CROSSFADE = 1.6;
const DUCKED = 0.55;
const WAKING_EVENTS = ['pointerdown', 'pointerup', 'touchend', 'keydown', 'click'];

/** @type {AudioDesk | null} */
let desk = null;

export function start(settings) {
  desk ??= new AudioDesk();
  desk.setVolumes(settings);
}

export const setVolumes = settings => desk?.setVolumes(settings);
/** Returns at once: the game carries on while a tune downloads. */
export function playMusic(id) {
  desk?.playMusic(id);
}
export const duck = quiet => desk?.duck(quiet);
export const mumble = (speaker, text, mood) => desk?.mumble(speaker, text, mood);
export const effect = name => desk?.effect(name);
export const ring = bell => desk?.ring(bell);

class AudioDesk {
  constructor() {
    this.context = new (window.AudioContext ?? window.webkitAudioContext)();
    this.musicVolume = this.gain(0, this.context.destination);
    this.effectsVolume = this.gain(0, this.context.destination);
    this.ducking = this.gain(1, this.musicVolume);
    this.tunes = new Map();
    this.wanted = null;
    this.playing = null;
    this.voice = null;
    this.context.addEventListener('statechange', () => { document.documentElement.dataset.sound = this.context.state; });
    const wake = () => this.wake();
    WAKING_EVENTS.forEach(name => window.addEventListener(name, wake, { capture: true, passive: true }));
    document.addEventListener('visibilitychange', () => (document.hidden ? this.context.suspend() : this.wake()));
  }

  wake() {
    if (this.context.state !== 'running' && !document.hidden) {
      this.context.resume().catch(() => {});
    }
  }

  gain(value, output) {
    const node = this.context.createGain();
    node.gain.value = value;
    node.connect(output);
    return node;
  }

  glide(parameter, value, seconds) {
    const now = this.context.currentTime;
    parameter.cancelScheduledValues(now);
    parameter.setValueAtTime(parameter.value, now);
    parameter.linearRampToValueAtTime(value, now + seconds);
  }

  /** Volumes are squared so the slider's halfway point sounds halfway. */
  setVolumes({ musicVolume, effectsVolume, muted }) {
    this.glide(this.musicVolume.gain, muted ? 0 : musicVolume ** 2, 0.1);
    this.glide(this.effectsVolume.gain, muted ? 0 : effectsVolume ** 2, 0.1);
  }

  duck(quiet) {
    this.glide(this.ducking.gain, quiet ? DUCKED : 1, 0.5);
  }

  async playMusic(id) {
    if (this.wanted === id) {
      return;
    }
    this.wanted = id;
    const tune = await this.tune(id);
    if (this.wanted === id) {
      this.fadeOut();
      this.playing = tune && this.loop(tune);
      document.documentElement.dataset.music = tune ? id : 'none';
    }
  }

  fadeOut() {
    if (this.playing) {
      this.glide(this.playing.level.gain, 0, CROSSFADE);
      this.playing.source.stop(this.context.currentTime + CROSSFADE + 0.1);
    }
  }

  loop({ buffer, loopStart, loopEnd }) {
    const level = this.gain(0, this.ducking);
    const source = this.context.createBufferSource();
    Object.assign(source, { buffer, loop: true, loopStart, loopEnd });
    source.connect(level);
    source.start();
    this.glide(level.gain, 1, CROSSFADE * 0.6);
    return { source, level };
  }

  tune(id) {
    if (!this.tunes.has(id)) {
      this.tunes.set(id, this.fetchTune(id).catch(error => {
        console.warn(`The music "${id}" could not be played.`, error);
        this.tunes.delete(id);
        return null;
      }));
    }
    return this.tunes.get(id);
  }

  async fetchTune(id) {
    this.manifest ??= fetch(MANIFEST).then(response => response.json());
    const manifest = await this.manifest;
    const entry = manifest.tracks.find(track => track.id === id);
    const buffer = await this.decodeFirst(entry.files);
    return { buffer, loopStart: entry.loopStartSample / entry.sampleRate, loopEnd: entry.loopEndSample / entry.sampleRate };
  }

  /** Opus first; MP3 for browsers that cannot read it. */
  async decodeFirst(files) {
    const urls = [...files].sort((a, b) => Number(b.format === 'opus') - Number(a.format === 'opus')).map(file => file.url);
    for (const url of urls) {
      try {
        const response = await fetch(url);
        return await this.context.decodeAudioData(await response.arrayBuffer());
      } catch (error) {
        console.info(`Skipping ${url}`, error);
      }
    }
    throw new Error('no playable file');
  }

  note({ from, to = from, at = 0, seconds, level, shape = 'sine', output = this.effectsVolume }) {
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

  effect(name) {
    if (this.context.state === 'running') {
      EFFECTS[name]?.forEach(note => (note.rush ? this.rush(note) : this.note(note)));
    }
  }

  /** A breath of noise through a filter that slides: whooshes, thumps and crackles. */
  rush({ rush, from, to = from, at = 0, seconds, level }) {
    const begin = this.context.currentTime + at;
    const source = this.context.createBufferSource();
    source.buffer = this.hiss ??= this.makeHiss();
    const filter = this.context.createBiquadFilter();
    filter.type = rush;
    filter.frequency.setValueAtTime(from, begin);
    filter.frequency.exponentialRampToValueAtTime(to, begin + seconds);
    const envelope = this.gain(0, this.effectsVolume);
    envelope.gain.setValueAtTime(0, begin);
    envelope.gain.linearRampToValueAtTime(level, begin + Math.min(0.02, seconds * 0.3));
    envelope.gain.exponentialRampToValueAtTime(0.0008, begin + seconds);
    source.connect(filter).connect(envelope);
    source.start(begin, Math.random(), seconds + 0.05);
  }

  makeHiss() {
    const buffer = this.context.createBuffer(1, this.context.sampleRate * 2, this.context.sampleRate);
    const samples = buffer.getChannelData(0);
    for (let index = 0; index < samples.length; index++) {
      samples[index] = Math.random() * 2 - 1;
    }
    return buffer;
  }

  /** One of the moonbells, 0 the lowest. */
  ring(bell) {
    if (this.context.state === 'running') {
      chime([MOONBELLS[bell]], 0, 1.1, 0.4).forEach(note => this.note(note));
    }
  }

  /** Speaks a line in nonsense: one buzz per syllable through two "vowel" filters, at the speaker's own pitch. */
  mumble(speaker, text, mood) {
    this.hush();
    if (this.context.state !== 'running') {
      return;
    }
    const voice = VOICES[speaker] ?? VOICES.Pip;
    const throat = this.gain(0.9, this.effectsVolume);
    this.voice = throat;
    for (const { at, seconds, pitch, vowel } of syllables(text, voice, mood)) {
      for (const formant of vowel) {
        const mouth = this.context.createBiquadFilter();
        Object.assign(mouth, { type: 'bandpass' });
        mouth.frequency.value = formant * voice.size;
        mouth.Q.value = 5;
        mouth.connect(throat);
        this.note({ from: pitch, to: pitch * 0.9, at, seconds, level: 0.55, shape: voice.shape, output: mouth });
      }
    }
  }

  hush() {
    if (this.voice) {
      this.glide(this.voice.gain, 0, 0.04);
      this.voice = null;
    }
  }
}

const chime = (pitches, gap, seconds, level) => pitches.flatMap((from, index) => [
  { from, at: index * gap, seconds, level },
  { from: from * 2.01, at: index * gap, seconds: seconds * 0.6, level: level * 0.3 },
]);

/** E, F sharp, G sharp, B and C sharp: the key of the forest music, which plays the same tune. */
const MOONBELLS = [659.26, 739.99, 830.61, 987.77, 1108.73];

const crackle = Array.from({ length: 9 }, (_, index) => ({ rush: 'highpass', from: 4200, at: 0.28 + index * 0.075 + (index % 3) * 0.02, seconds: 0.035, level: 0.07 }));

/** A rising call, then everybody holds the last chord. */
const fanfare = [
  ...[[493.88, 0], [493.88, 0.16], [493.88, 0.32], [739.99, 0.48], [659.26, 0.8], [739.99, 0.96]].map(([from, at]) => ({ from, at, seconds: 0.3, level: 0.16, shape: 'sawtooth' })),
  ...[493.88, 622.25, 739.99, 987.77].map(from => ({ from, at: 1.2, seconds: 1.7, level: 0.1, shape: 'sawtooth' })),
  ...chime([987.77, 1244.5, 1479.98, 1975.53], 0.09, 1.3, 0.16).map(note => ({ ...note, at: note.at + 1.2 })),
];

const EFFECTS = {
  tap: [{ from: 620, to: 420, seconds: 0.07, level: 0.25, shape: 'triangle' }],
  place: [{ from: 240, to: 110, seconds: 0.12, level: 0.5, shape: 'triangle' }, { from: 1250, to: 900, seconds: 0.05, level: 0.12 }],
  bonk: [{ from: 190, to: 85, seconds: 0.22, level: 0.6, shape: 'triangle' }],
  clue: chime([784, 988, 1319], 0.1, 0.7, 0.28),
  fanfare,
  rocket: [{ from: 520, to: 1500, seconds: 0.55, level: 0.035 }, { rush: 'bandpass', from: 700, to: 2600, seconds: 0.55, level: 0.06 }],
  burst: [{ rush: 'lowpass', from: 900, to: 90, seconds: 0.5, level: 0.42 }, ...crackle],
  solved: chime([523, 659, 784, 1047, 1319], 0.11, 0.9, 0.28),
};
