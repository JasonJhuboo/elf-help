// The one look of the game: thumbed clay at dusk with glowing windows, posed a few times a second like a puppet film.
export const LOOK = {
  roughness: 0.8,
  thumbprints: 0.85,
  rim: 0.2,
  sky: 0x4a5a94,
  /** Where haze starts and ends, beyond Pip. */
  fogNear: 1,
  fogFar: 22,
  /** Indoors, firelight takes over from the moon and the dark closes in round the room. */
  indoors: { sky: 0x1b2148, fill: { sky: 0xfff1e4, ground: 0x8f8496, strength: 1.15 }, moon: { colour: 0xffeedd, strength: 1.35 }, lampStrength: 3.2 },
  fill: { sky: 0x8fa6ec, ground: 0x5a4a78, strength: 1.35 },
  moon: { colour: 0xa9bcff, strength: 1.6, from: [-5, 9, 7] },
  /** Night falls a little further for the fireworks, and each one lights up the snow. */
  fireworks: { sky: 0x1a2150, dimming: 0.5, flash: 34, flashReach: 13 },
  reflections: 0.15,
  glow: 2.6,
  lampStrength: 7,
  framesPerSecond: 12,
};
