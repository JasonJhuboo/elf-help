// All the game's sound: looping music that crossfades, and effects and mumbled voices made on the spot.
// Browsers stay silent until the first tap or key press, so this listens for one and wakes the sound then.
import { Ambience } from './ambience.js';
import { VOICES, syllables } from './mumbles.js';
import { EFFECTS, FOOTSTEPS, MOONBELLS, SoundMaker, chime } from './sounds.js';

const MANIFEST = 'audio/music/music-manifest.json';
const CROSSFADE = 1.6;
const DUCKED = 0.55;
/** A two-minute tune takes 40 MB once unpacked, so only the last few are kept or a phone runs out of memory. */
const TUNES_KEPT = 2;
/** Seconds the music steps back for, so the big moments are heard clearly. */
const SPOTLIGHTS = { clue: 0.7, solved: 1.1, chapterend: 1.4, fanfare: 2.8 };
const SPOTLIT = 0.3;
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
/** @param {'snow' | 'ice' | 'wood' | 'stone'} ground */
export const footstep = ground => desk?.footstep(ground);
/** @param {{ wind: boolean, fire: boolean }} around */
export const surround = around => desk?.ambience.surround(around);

class AudioDesk {
  constructor() {
    this.context = new (window.AudioContext ?? window.webkitAudioContext)();
    this.musicVolume = this.gain(0, this.context.destination);
    this.effectsVolume = this.gain(0, this.context.destination);
    this.spotlight = this.gain(1, this.musicVolume);
    this.ducking = this.gain(1, this.spotlight);
    this.maker = new SoundMaker(this.context, this.effectsVolume);
    this.ambience = new Ambience(this.maker);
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

  /** Dips the music, then brings it back. */
  stepBack(seconds) {
    const { gain } = this.spotlight;
    this.glide(gain, SPOTLIT, 0.06);
    gain.setValueAtTime(SPOTLIT, this.context.currentTime + seconds);
    gain.linearRampToValueAtTime(1, this.context.currentTime + seconds + 0.9);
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

  /** The newest tune goes last, and the oldest are forgotten. */
  tune(id) {
    const tune = this.tunes.get(id) ?? this.fetchTune(id).catch(error => {
      console.warn(`The music "${id}" could not be played.`, error);
      this.tunes.delete(id);
      return null;
    });
    this.tunes.delete(id);
    this.tunes.set(id, tune);
    [...this.tunes.keys()].slice(0, -TUNES_KEPT).forEach(old => this.tunes.delete(old));
    return tune;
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

  effect(name) {
    if (this.context.state !== 'running' || !EFFECTS[name]) {
      return;
    }
    this.maker.play(EFFECTS[name]);
    if (SPOTLIGHTS[name]) {
      this.stepBack(SPOTLIGHTS[name]);
    }
  }

  /** No two sound quite the same. */
  footstep(ground) {
    if (this.context.state === 'running') {
      this.maker.play(FOOTSTEPS[ground], 0.88 + Math.random() * 0.24);
    }
  }

  /** One of the moonbells, 0 the lowest. */
  ring(bell) {
    if (this.context.state === 'running') {
      this.maker.play(chime([MOONBELLS[bell]], 0, 1.1, 0.4));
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
        this.maker.note({ from: pitch, to: pitch * 0.9, at, seconds, level: 0.55, shape: voice.shape, output: mouth });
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
