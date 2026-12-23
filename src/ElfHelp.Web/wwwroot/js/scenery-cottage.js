// Mrs Claus's cottage from outside, and her garden.
import { BULBS, CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, PINE, RED, SNOW, STONE, WOOD } from './paint.js';

/** @type {Record<string, import('./scenery.js').Builder>} */
export const GARDEN = {
  Cottage: cottage,
  Fence: fence,
  Bridge: bridge,
  BootPrints: bootPrints,
  FlourTrail: flourTrail,
  Well: well,
  BirdTable: birdTable,
};

const FRONT = 1.5;

/** Round and thatched with snow; the windows are dark because nobody is home. */
function cottage({ clay, snow, glow }) {
  const plaster = 0xf3c9c0;
  clay.turned([[0, 0], [2.12, 0], [2.16, 0.4], [2.08, 2.2], [0, 2.25]], plaster, { scale: [1.05, 1, 0.75], lump: 0.03 });
  clay.turned([[0, 0], [2.24, 0], [2.24, 0.3], [2.1, 0.36], [0, 0.36]], STONE, { scale: [1.05, 1, 0.76] });
  clay.turned([[2.3, 1.5], [2.62, 1.45], [2.55, 1.66], [1.9, 2.4], [1.0, 3.1], [0, 3.4]], 0x9a5d3a, { at: [0, 0.6, 0], scale: [1.05, 1, 0.82], lump: 0.03 });
  snow.turned([[2.5, 1.62], [2.6, 1.72], [2.02, 2.46], [1.1, 3.2], [0.4, 3.52], [0, 3.56]], SNOW, { at: [0, 0.6, 0], scale: [1.05, 1, 0.82], lump: 0.05 });
  for (let drip = 0; drip < 17; drip++) {
    const angle = (drip / 16) * Math.PI;
    snow.ball([Math.cos(angle) * 2.66, 2.22 - Math.abs(Math.sin(drip * 1.9)) * 0.05, Math.sin(angle) * 2.08], [0.24, 0.15 + Math.sin(drip * 2.3) * 0.035, 0.16], SNOW, { rot: [0, -angle + Math.PI / 2, 0] });
  }
  roundDoor(clay, snow, glow);
  for (const side of [1, -1]) cottageWindow(clay, snow, glow, side);
  clay.block([1.45, 3.5, 0.1], [0.55, 1.6, 0.55], 0.1, STONE);
  snow.ball([1.45, 4.34, 0.1], [0.36, 0.13, 0.36], SNOW);
  for (let bulb = 0; bulb < 15; bulb++) {
    const angle = Math.PI * (0.12 + (bulb / 14) * 0.76);
    glow.ball([Math.cos(angle) * 2.62, 2.02 - Math.abs(Math.sin(bulb * 1.57)) * 0.05, Math.sin(angle) * 2.05], 0.05, BULBS[bulb % 4]);
  }
}

function roundDoor(clay, snow, glow) {
  clay.ball([0, 0.92, FRONT + 0.02], [0.68, 0.92, 0.17], DARK_WOOD);
  clay.block([0, 0.45, FRONT + 0.06], [1.3, 0.9, 0.22], 0.07, DARK_WOOD);
  clay.ball([0, 0.92, FRONT + 0.1], [0.55, 0.8, 0.17], RED);
  clay.block([0, 0.48, FRONT + 0.14], [1.06, 0.85, 0.22], 0.06, RED);
  clay.ball([0.36, 0.78, FRONT + 0.29], 0.055, GOLD);
  clay.block([-0.47, 0.75, FRONT + 0.27], [0.09, 1.0, 0.04], 0.015, 0x2a1c26);
  clay.ball([0, 1.2, FRONT + 0.27], [0.19, 0.17, 0.04], CREAM);
  for (const [x, y] of [[0, 1.17], [-0.045, 1.215], [0.045, 1.215]]) clay.ball([x, y, FRONT + 0.31], 0.05, 0xd9486a);
  clay.block([0, 0.08, FRONT + 0.5], [1.5, 0.16, 0.65], 0.07, STONE);
  snow.ball([0.68, 0.14, FRONT + 0.55], [0.25, 0.13, 0.25], SNOW);
  for (const side of [1, -1]) glow.ball([side * 0.88, 1.2, FRONT + 0.1], [0.075, 0.1, 0.075], LAMPLIGHT);
}

function cottageWindow(clay, snow, glow, side) {
  const x = side * 1.52;
  clay.placed([x, 0, FRONT - 0.12], side * 0.52, 1, inner => {
    inner.ball([0, 1.02, 0], [0.46, 0.46, 0.13], WOOD);
    inner.block([0, 0.52, 0.12], [0.86, 0.15, 0.3], 0.05, PINE);
    [-0.27, -0.09, 0.09, 0.27].forEach((across, index) => inner.ball([across, 0.64, 0.16], [0.1, 0.08, 0.09], index % 2 ? RED : PINE));
  });
  glow.placed([x, 0, FRONT - 0.12], side * 0.52, 1, inner => inner.ball([0, 1.02, 0.05], [0.36, 0.36, 0.11], NIGHT, { lump: 0 }));
  clay.placed([x, 0, FRONT - 0.12], side * 0.52, 1, inner => {
    inner.block([0, 1.02, 0.16], [0.05, 0.72, 0.05], 0.02, WOOD);
    inner.block([0, 1.02, 0.16], [0.72, 0.05, 0.05], 0.02, WOOD);
  });
  snow.placed([x, 0, FRONT - 0.12], side * 0.52, 1, inner => inner.ball([0, 0.69, 0.2], [0.38, 0.05, 0.1], SNOW));
}

function fence({ clay, snow }) {
  for (let post = -2; post <= 2; post++) {
    const height = 0.72 + Math.sin(post * 2.1) * 0.05;
    clay.block([post * 0.38, height / 2, 0], [0.2, height, 0.09], 0.04, CREAM, { rot: [0, 0, Math.sin(post * 3) * 0.04] });
    snow.ball([post * 0.38, height + 0.02, 0], [0.13, 0.075, 0.09], SNOW);
  }
  for (const y of [0.24, 0.5]) clay.block([0, y, -0.06], [1.8, 0.1, 0.06], 0.025, 0xeadbc2);
}

function bridge(kit) {
  Object.values(kit).reduce((inner, builder) => () => builder.placed([0, 0.36, 0], 0, 1, inner), () => bridgeOverStream(kit))();
}

function bridgeOverStream({ clay, snow, glow, ice }) {
  ice.ball([0, -0.16, 0], [4.7, 0.1, 0.82], 0x7fc0e2, { lump: 0 });
  for (const x of [-2.6, -1.4, 1.5, 2.9]) ice.worm([[x - 0.4, -0.06, 0.1], [x, -0.06, -0.15], [x + 0.4, -0.06, 0.05]], [0.004, 0.016, 0.004], 0xf2fbff, { lump: 0 });
  for (let plank = 0; plank < 9; plank++) {
    const along = (plank / 8 - 0.5) * 3;
    const rise = Math.cos((along / 3) * Math.PI) * 0.42;
    clay.block([0, 0.1 + rise, along], [1.35, 0.11, 0.35], 0.04, plank % 2 ? PALE_WOOD : WOOD, { rot: [along * 0.24, 0, 0] });
  }
  for (const side of [1, -1]) {
    clay.worm([[side * 0.66, 0.62, -1.5], [side * 0.66, 1.08, 0], [side * 0.66, 0.62, 1.5]], [0.06], DARK_WOOD);
    snow.worm([[side * 0.66, 0.7, -1.3], [side * 0.66, 1.16, 0], [side * 0.66, 0.7, 1.3]], [0.045], SNOW);
    for (const along of [-1.4, 0, 1.4]) clay.worm([[side * 0.66, 0, along], [side * 0.66, along ? 0.72 : 1.12, along]], [0.065], DARK_WOOD);
  }
  clay.ring([0.66, 1.28, 0], 0.07, 0.015, DARK_WOOD);
  glow.ball([0.66, 1.14, 0.12], [0.09, 0.12, 0.09], LAMPLIGHT);
}

function bootPrints({ clay }, random, rise) {
  const dent = 0x5f70a6;
  [[-1.0, 0.24], [-0.4, -0.24], [0.25, 0.26], [0.9, -0.22]].forEach(([x, z]) => {
    const y = rise(x, z) + 0.02;
    clay.ball([x + 0.12, y, z], [0.3, 0.035, 0.2], dent, { lump: 0 });
    clay.ball([x - 0.24, y, z], [0.16, 0.035, 0.16], dent, { lump: 0 });
    for (const ridge of [0, 0.13, 0.26]) clay.block([x + ridge, y + 0.035, z], [0.04, 0.02, 0.28], 0.008, 0xa9b8e0, { lump: 0 });
  });
}

/** Spilt flour: so pale it shows up even in shadow, thrown about, with a split sack's scrap at one end. */
function flourTrail({ clay, glow }, random, rise) {
  for (let puff = 0; puff < 150; puff++) {
    const along = (puff / 149) * 5 - 1.4;
    const spread = (random() + random() - 1) * 0.42;
    const size = 0.03 + (1 - Math.abs(spread) / 0.42) * random() * 0.13;
    const across = Math.sin(along * 1.5) * 0.24 + spread;
    glow.ball([along, rise(along, across) + 0.03, across], [size * 1.25, 0.012 + size * 0.22, size], puff % 3 ? 0x9a9587 : 0x8f8468, { lump: 0 });
  }
  clay.ball([-1.6, rise(-1.6, -0.1) + 0.1, -0.1], [0.3, 0.17, 0.22], 0xb98a4e, { rot: [0, 0.4, 0.2] });
  clay.ball([-1.36, rise(-1.36, -0.1) + 0.09, -0.08], [0.1, 0.1, 0.13], 0xfff6dd);
}

function well({ clay, snow }) {
  for (let row = 0; row < 3; row++) {
    for (let stone = 0; stone < 11; stone++) {
      const angle = ((stone + (row % 2) * 0.5) / 11) * Math.PI * 2;
      clay.ball([Math.cos(angle) * 0.62, 0.14 + row * 0.22, Math.sin(angle) * 0.62], [0.19, 0.125, 0.14], (stone + row) % 3 ? STONE : 0x858c9c, { rot: [0, -angle + Math.PI / 2, 0] });
    }
  }
  clay.ball([0, 0.4, 0], [0.55, 0.06, 0.55], 0x2b3d73);
  for (const side of [1, -1]) {
    clay.worm([[side * 0.62, 0.4, 0], [side * 0.62, 1.7, 0]], [0.065], DARK_WOOD);
    clay.block([side * 0.36, 1.86, 0], [0.92, 0.1, 1.05], 0.04, RED, { rot: [0, 0, -side * 0.62] });
    snow.block([side * 0.36, 1.95, 0], [0.88, 0.12, 1.0], 0.055, SNOW, { rot: [0, 0, -side * 0.62], lump: 0.03 });
  }
  clay.worm([[-0.62, 1.3, 0], [0.62, 1.3, 0]], [0.05], WOOD);
  clay.worm([[0, 1.28, 0], [0, 0.95, 0]], [0.018], CREAM);
  clay.turned([[0, 0], [0.12, 0], [0.16, 0.22], [0.13, 0.22], [0, 0.15]], PALE_WOOD, { at: [0, 0.72, 0] });
  for (let index = 0; index < 9; index++) {
    const angle = (index / 9) * Math.PI * 2;
    snow.ball([Math.cos(angle) * 0.64, 0.7, Math.sin(angle) * 0.64], [0.19, 0.075, 0.13], SNOW, { rot: [0, -angle + Math.PI / 2, 0] });
  }
}

function birdTable({ clay, snow }) {
  clay.worm([[0, 0, 0], [0, 1.2, 0]], [0.07], WOOD);
  clay.block([0, 1.22, 0], [0.75, 0.08, 0.6], 0.03, PALE_WOOD);
  for (const side of [1, -1]) {
    clay.worm([[side * 0.28, 1.22, 0], [side * 0.28, 1.65, 0]], [0.035], WOOD);
    clay.block([side * 0.2, 1.75, 0], [0.5, 0.07, 0.6], 0.03, PINE, { rot: [0, 0, -side * 0.6] });
    snow.block([side * 0.2, 1.82, 0], [0.47, 0.08, 0.56], 0.035, SNOW, { rot: [0, 0, -side * 0.6] });
  }
  clay.ball([0.05, 1.35, 0.08], [0.1, 0.095, 0.12], 0x8a5a3a);
  clay.ball([0.05, 1.34, 0.15], [0.075, 0.07, 0.06], 0xe0552f);
  clay.ball([0.05, 1.45, 0.13], 0.065, 0x8a5a3a);
  clay.ball([0.05, 1.44, 0.2], [0.014, 0.014, 0.03], GOLD);
  snow.ball([0, 0, 0], [0.28, 0.12, 0.28], SNOW);
}
