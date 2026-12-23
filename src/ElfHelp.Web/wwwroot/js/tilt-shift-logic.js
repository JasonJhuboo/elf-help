// Tilt-shift as pure rules (adapted from the Stormcrag RPG) (no three.js, no DOM), tested on their own in Jint; tilt-shift.js draws it with
// the same numbers. A photographed miniature is sharp in a band across the middle (where the hero stands) and blurred
// towards the top and bottom, a little more saturated, darker in the corners. The blur is a separable Gaussian at half
// resolution blended in by a vertical mask, so its cost does not grow with the blur's strength; it is off on the low tier
// (phones keep their frame rate: the toy colours and lights are in the materials, not in this pass).

/**
 * The look: the middle of the sharp band (0 bottom, 1 top of the screen), its half height, the feather over which the
 * blur comes in, the saturation of the final picture, the strength of the vignette and the blur's spread (in half-size
 * texels per tap).
 */
export const TILT_SHIFT = Object.freeze({ focus: 0.5, band: 0.27, feather: 0.36, saturation: 1.06, vignette: 0.16, spread: 1.2 });

/** The quality tiers: whether the pass runs, the blur's taps either side of the centre and multisampling of the scene. */
export const TILT_SHIFT_TIERS = Object.freeze({
  low: { enabled: false, taps: 0, samples: 0 },
  medium: { enabled: true, taps: 5, samples: 2 },
  high: { enabled: true, taps: 7, samples: 4 },
});

/**
 * @param {number} edge0
 * @param {number} edge1
 * @param {number} x
 * @returns {number}
 */
export function smoothstep(edge0, edge1, x) {
  const t = Math.min(1, Math.max(0, (x - edge0) / (edge1 - edge0)));
  return t * t * (3 - 2 * t);
}

/**
 * How much of the blurred picture shows at a height on the screen (v: 0 bottom, 1 top): none in the sharp band, all of it
 * beyond the feather. The shader's tiltMask is the same formula.
 * @param {number} v
 * @param {{ focus: number, band: number, feather: number }} [look]
 * @returns {number} 0..1
 */
export function tiltMask(v, look = TILT_SHIFT) {
  return smoothstep(look.band, look.band + look.feather, Math.abs(v - look.focus));
}

/**
 * The darkening of the corners at a screen point (u, v in 0..1): 1 in the middle, down to 1 - strength in the corners.
 * The shader's vignette is the same formula.
 * @param {number} u
 * @param {number} v
 * @param {number} [strength]
 * @returns {number}
 */
export function vignette(u, v, strength = TILT_SHIFT.vignette) {
  const distance = Math.hypot(u - 0.5, (v - 0.5) * 0.9);
  return 1 - strength * smoothstep(0.32, 0.78, distance);
}

/**
 * One side of a normalised Gaussian kernel: weights[0] is the centre tap, weights[k] the pair k taps either side, so
 * weights[0] + 2 * (weights[1] + ... ) is 1.
 * @param {number} taps taps either side of the centre (0: no blur)
 * @returns {number[]}
 */
export function blurWeights(taps) {
  if (taps <= 0) {
    return [1];
  }
  const sigma = taps / 2;
  const weights = [];
  for (let k = 0; k <= taps; k++) {
    weights.push(Math.exp(-(k * k) / (2 * sigma * sigma)));
  }
  const total = weights[0] + 2 * weights.slice(1).reduce((sum, weight) => sum + weight, 0);
  return weights.map(weight => weight / total);
}

/**
 * The tier's settings by render quality name (an unknown name is the high tier).
 * @param {string} name
 * @returns {{ enabled: boolean, taps: number, samples: number }}
 */
export function tiltShiftTier(name) {
  return TILT_SHIFT_TIERS[/** @type {keyof typeof TILT_SHIFT_TIERS} */ (name)] ?? TILT_SHIFT_TIERS.high;
}

/**
 * The size of the half-resolution blur targets for a drawing buffer (device pixels), at least one texel.
 * @param {number} width
 * @param {number} height
 * @returns {{ width: number, height: number }}
 */
export function blurSize(width, height) {
  return { width: Math.max(1, Math.round(width / 2)), height: Math.max(1, Math.round(height / 2)) };
}
