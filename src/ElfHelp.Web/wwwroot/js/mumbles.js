// How each character mumbles: which notes, how fast and how long. No sound is made here.

/** Pitch in hertz, seconds per syllable, how much the pitch wanders, and mouth size (big mouths sound deeper). */
export const VOICES = {
  Pip: { pitch: 330, pace: 0.095, wander: 0.22, size: 1.25, shape: 'sawtooth' },
  Bramble: { pitch: 118, pace: 0.13, wander: 0.12, size: 0.8, shape: 'sawtooth' },
  Santa: { pitch: 92, pace: 0.19, wander: 0.1, size: 0.72, shape: 'sawtooth' },
  'Mrs Claus': { pitch: 235, pace: 0.12, wander: 0.18, size: 1.08, shape: 'sawtooth' },
  Waddles: { pitch: 290, pace: 0.075, wander: 0.3, size: 1.1, shape: 'square' },
  Tansy: { pitch: 520, pace: 0.075, wander: 0.3, size: 1.5, shape: 'triangle' },
  Juniper: { pitch: 205, pace: 0.11, wander: 0.25, size: 1, shape: 'sawtooth' },
  Thistle: { pitch: 150, pace: 0.115, wander: 0.2, size: 0.88, shape: 'sawtooth' },
  Grub: { pitch: 98, pace: 0.12, wander: 0.2, size: 0.85, shape: 'square' },
  Nub: { pitch: 175, pace: 0.09, wander: 0.28, size: 1.05, shape: 'square' },
  Hoot: { pitch: 215, pace: 0.16, wander: 0.15, size: 0.95, shape: 'triangle' },
  Flurry: { pitch: 255, pace: 0.09, wander: 0.35, size: 1.15, shape: 'triangle' },
  'Snow Globe': { pitch: 140, pace: 0.2, wander: 0.4, size: 0.85, shape: 'triangle' },
  'Toy Machine': { pitch: 262, pace: 0.11, wander: 0.5, size: 1.2, shape: 'square' },
};

const VOWELS = { a: [800, 1250], e: [480, 2000], i: [320, 2300], o: [480, 880], u: [340, 800], y: [320, 2100] };
const MOOD_PITCH = { Happy: 1.12, Surprised: 1.25, Worried: 1.06, Thinking: 0.95, Sleepy: 0.8 };
const MOST_SYLLABLES = 18;

/** One entry per vowel sound: when it starts, how long it lasts, its pitch and its vowel. */
export function syllables(text, voice, mood) {
  const sounds = [];
  const lift = MOOD_PITCH[mood] ?? 1;
  let at = 0;
  for (const word of text.toLowerCase().split(/\s+/)) {
    for (const [vowel] of word.matchAll(/[aeiouy]+/g)) {
      const wobble = Math.sin(vowel.charCodeAt(0) * 3.7 + sounds.length * 2.3);
      sounds.push({ at, seconds: voice.pace * 1.15, pitch: voice.pitch * lift * (1 + wobble * voice.wander * 0.5), vowel: VOWELS[vowel[0]] });
      at += voice.pace;
    }
    at += voice.pace * (/[.,!?]/.test(word) ? 1.8 : 0.45);
    if (sounds.length >= MOST_SYLLABLES) {
      break;
    }
  }
  return sounds;
}
