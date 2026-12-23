// Everything that stands outdoors round the workshop, modelled in clay. Each builder draws one prop about its own origin,
// facing the camera.
import { BULBS, CREAM, DARK_WOOD, GOLD, LAMPLIGHT, RED, SNOW, STONE, WOOD } from './paint.js';

/** @type {Record<string, import('./scenery.js').Builder>} */
export const OUTDOOR = {
  Workshop: workshop,
  Pine: pine,
  CandyCane: candyCane,
  Lamp: lamp,
  Snowman: snowman,
  Presents: presents,
  BakeryStall: bakeryStall,
  Pond: pond,
  Signpost: signpost,
  SnowMound: snowMound,
  Pawprint: pawprint,
};

function pine({ clay, snow }, random) {
  const green = [0x2c7a4b, 0x276b45, 0x34875a][Math.floor(random() * 3)];
  clay.worm([[0, -0.2, 0], [0, 0.5, 0]], [0.16, 0.14], DARK_WOOD);
  const tiers = [[0.86, 0.35, 0.95], [0.7, 0.9, 0.85], [0.52, 1.4, 0.75], [0.34, 1.85, 0.7]];
  for (const [radius, base, height] of tiers) {
    const lean = [(random() - 0.5) * 0.08, 0, (random() - 0.5) * 0.08];
    clay.turned([[0, 0.02], [radius * 0.8, -0.03], [radius, 0.05], [radius * 0.78, height * 0.32], [radius * 0.36, height * 0.75], [0, height]], green, { at: [0, base, 0], rot: lean, lump: 0.03 });
    snow.turned([[radius * 0.82, height * 0.26], [radius * 0.74, height * 0.4], [radius * 0.4, height * 0.77], [0.02, height * 1.05], [0, height * 1.06]], SNOW, { at: [0, base + 0.01, 0], rot: lean, lump: 0.05 });
  }
}

function candyCane({ clay, snow }) {
  const point = t => {
    if (t < 0.68) {
      return [0, (t / 0.68) * 1.35, 0];
    }
    const angle = ((t - 0.68) / 0.32) * Math.PI * 1.05;
    return [0.27 - Math.cos(angle) * 0.27, 1.35 + Math.sin(angle) * 0.27, 0];
  };
  const bands = 15;
  for (let band = 0; band < bands; band++) {
    const from = band / bands;
    const to = (band + 1) / bands;
    clay.worm([point(from), point((from + to) / 2), point(to)], [0.095], band % 2 ? CREAM : RED, { lump: 0.004 });
  }
  snow.ball([0, 0.02, 0], [0.27, 0.13, 0.25], SNOW);
}

function lamp({ clay, snow, glow }) {
  clay.turned([[0, 0], [0.2, 0], [0.19, 0.1], [0.09, 0.2], [0.06, 0.35]], 0x34495e);
  clay.worm([[0, 0.2, 0], [0, 1.85, 0]], [0.055], 0x34495e);
  clay.turned([[0, 0], [0.1, 0.0], [0.17, 0.08], [0.17, 0.12], [0, 0.12]], 0x34495e, { at: [0, 1.8, 0] });
  glow.ball([0, 2.07, 0], [0.15, 0.17, 0.15], LAMPLIGHT);
  clay.turned([[0, 0], [0.23, 0], [0.21, 0.07], [0.08, 0.2], [0, 0.22]], 0x34495e, { at: [0, 2.2, 0] });
  snow.ball([0, 2.35, 0], [0.18, 0.1, 0.18], SNOW);
  clay.fluff([0, 1.5, 0], 0.075, 0.05, 7, 0x2c7a4b);
  clay.ball([0, 1.47, 0.12], [0.05, 0.05, 0.04], RED);
  clay.ball([0.08, 1.5, 0.1], [0.065, 0.045, 0.03], RED);
  clay.ball([-0.08, 1.5, 0.1], [0.065, 0.045, 0.03], RED);
  snow.ball([0, 0.02, 0], [0.32, 0.12, 0.3], SNOW);
}

function snowman({ clay, snow }) {
  snow.ball([0, 0.42, 0], [0.55, 0.5, 0.52], SNOW);
  snow.ball([0, 1.05, 0], [0.4, 0.37, 0.38], SNOW);
  snow.ball([0, 1.58, 0], [0.3, 0.28, 0.29], SNOW);
  clay.ring([0, 1.34, 0], 0.27, 0.075, 0x2f6fb5, { rot: [Math.PI / 2 - 0.05, 0, 0] });
  clay.worm([[0.15, 1.3, 0.27], [0.2, 1.1, 0.4], [0.19, 0.95, 0.42]], [0.06, 0.07, 0.075], 0x2f6fb5);
  clay.worm([[0, 1.57, 0.27], [0.01, 1.55, 0.4], [0.015, 1.52, 0.54]], [0.055, 0.04, 0.012], 0xee7f22);
  for (const [x, y, z] of [[0.1, 1.67, 0.25], [-0.1, 1.67, 0.25], [0, 1.12, 0.385], [0, 0.97, 0.38], [-0.12, 1.46, 0.25], [-0.06, 1.43, 0.275], [0.01, 1.42, 0.28], [0.08, 1.44, 0.27]]) {
    clay.ball([x, y, z], y > 1.6 ? 0.038 : 0.026, 0x2c2a33);
  }
  for (const side of [1, -1]) {
    clay.worm([[side * 0.34, 1.12, 0], [side * 0.62, 1.28, 0.05], [side * 0.85, 1.42, 0.08]], [0.035, 0.028, 0.02], DARK_WOOD);
    clay.worm([[side * 0.68, 1.31, 0.05], [side * 0.72, 1.47, 0.06]], [0.022, 0.014], DARK_WOOD);
  }
  clay.turned([[0, 0], [0.34, 0], [0.33, 0.04], [0.2, 0.05], [0.2, 0.3], [0, 0.32]], 0x3a3f58, { at: [0.02, 1.8, 0], rot: [0, 0, -0.12] });
  clay.ring([0.02, 1.89, 0], 0.2, 0.03, RED, { rot: [Math.PI / 2, -0.12, 0] });
}

function present(clay, at, size, colour, ribbon, turn) {
  clay.placed(at, turn, 1, inner => {
    const [width, height, depth] = size;
    inner.block([0, height / 2, 0], size, 0.05, colour);
    inner.block([0, height / 2, 0], [width * 0.2, height * 1.05, depth * 1.05], 0.02, ribbon);
    inner.block([0, height / 2, 0], [width * 1.05, height * 1.03, depth * 0.2], 0.02, ribbon);
    for (const side of [1, -1]) {
      inner.ball([side * width * 0.17, height * 1.12, 0], [width * 0.18, width * 0.1, width * 0.1], ribbon, { rot: [0, 0, side * 0.45] });
    }
    inner.ball([0, height * 1.09, 0], width * 0.08, ribbon);
  });
}

function presents({ clay, snow }) {
  present(clay, [0, 0, 0], [0.75, 0.55, 0.6], RED, GOLD, 0.15);
  present(clay, [0.6, 0, 0.3], [0.5, 0.42, 0.5], 0x3b86c8, CREAM, -0.4);
  present(clay, [0.04, 0.58, -0.02], [0.46, 0.36, 0.42], 0x3a9b5c, RED, 0.6);
  present(clay, [-0.42, 0, 0.5], [0.36, 0.32, 0.36], 0x8d55b5, GOLD, 0.3);
  snow.ball([0.05, -0.03, 0.1], [0.95, 0.1, 0.75], SNOW);
}

function signpost({ clay, snow }) {
  clay.worm([[0, -0.1, 0], [0.02, 1.4, 0]], [0.075, 0.065], WOOD);
  for (const [height, tilt, side, colour] of [[1.2, 0.08, 1, 0x3a9b5c], [0.86, -0.07, -1, RED]]) {
    clay.block([side * 0.2, height, 0.07], [0.78, 0.25, 0.09], 0.04, colour, { rot: [0, 0, tilt] });
    clay.ball([side * 0.62, height + side * tilt * 0.4, 0.07], [0.13, 0.15, 0.045], colour, { rot: [0, 0, tilt] });
    for (let line = 0; line < 3; line++) {
      clay.ball([side * (0.02 + line * 0.18), height + (side * line * 0.18 + side * 0.02 - side * 0.2) * tilt, 0.12], [0.065, 0.03, 0.012], CREAM, { lump: 0 });
    }
  }
  snow.ball([0.02, 1.43, 0], [0.13, 0.08, 0.13], SNOW);
  snow.ball([0.2, 1.35, 0.07], [0.36, 0.05, 0.08], SNOW, { rot: [0, 0, 0.08] });
  snow.ball([0, 0, 0], [0.32, 0.14, 0.3], SNOW);
}

function snowMound({ snow }) {
  snow.ball([0, 0.02, 0], [0.62, 0.33, 0.5], SNOW, { lump: 0.04 });
  snow.ball([0.42, 0, 0.16], [0.36, 0.2, 0.32], SNOW, { lump: 0.03 });
}

function pond({ clay, snow, ice }) {
  ice.ball([0, -0.03, 0], [2.0, 0.1, 1.6], 0x7fc0e2, { lump: 0 });
  ice.ball([-0.5, 0.045, -0.35], [1.0, 0.035, 0.62], 0xb4def0, { rot: [0, 0.4, 0], lump: 0 });
  for (const [x, z, turn, bend] of [[0.3, 0.3, 0.5, 0.35], [-0.35, -0.2, -0.4, -0.4], [0.75, -0.45, 1.3, 0.25], [-0.9, 0.55, 0.15, 0.3]]) {
    ice.worm([[-0.5, 0, 0], [0, 0, bend * 0.5], [0.5, 0, 0]], [0.004, 0.016, 0.004], 0xf2fbff, { at: [x, 0.078, z], rot: [0, turn, 0], lump: 0 });
  }
  for (let index = 0; index < 22; index++) {
    const angle = (index / 22) * Math.PI * 2;
    const size = 0.24 + Math.sin(index * 2.3) * 0.07;
    snow.ball([Math.cos(angle) * 2.0, 0.02, Math.sin(angle) * 1.6], [size * 1.35, size * 0.65, size * 1.1], SNOW, { rot: [0, -angle, 0] });
  }
  for (const [x, z, size] of [[1.75, 1.15, 0.2], [1.98, 0.85, 0.14], [-1.7, -1.05, 0.18]]) {
    clay.ball([x, 0.1, z], [size, size * 0.8, size], STONE);
  }
}

function bakeryStall({ clay, snow, glow }) {
  clay.block([0, 0.42, 0.1], [1.9, 0.8, 0.8], 0.08, WOOD);
  for (let plank = -3; plank <= 3; plank++) {
    clay.block([plank * 0.26, 0.42, 0.52], [0.2, 0.68, 0.05], 0.02, plank % 2 ? 0xb97845 : 0xc78a55);
  }
  clay.block([0, 0.87, 0.14], [2.1, 0.11, 1.0], 0.045, 0xe0b27c);
  for (const side of [1, -1]) {
    clay.worm([[side * 0.9, 0, -0.25], [side * 0.9, 2.05, -0.25]], [0.065], DARK_WOOD);
    clay.worm([[side * 0.9, 0.85, 0.5], [side * 0.9, 1.8, 0.62]], [0.055], DARK_WOOD);
  }
  const stripes = 8;
  for (let stripe = 0; stripe < stripes; stripe++) {
    const x = (stripe - (stripes - 1) / 2) * 0.285;
    const colour = stripe % 2 ? CREAM : RED;
    clay.block([x, 1.97, 0.2], [0.287, 0.09, 1.3], 0.03, colour, { rot: [0.28, 0, 0] });
    clay.ball([x, 1.74, 0.84], [0.142, 0.13, 0.05], colour);
  }
  snow.block([0, 2.1, -0.1], [2.25, 0.16, 0.7], 0.075, SNOW, { rot: [0.28, 0, 0], lump: 0.03 });
  for (const [x, colour] of [[-0.72, 0xd89a54], [-0.42, 0xd89a54], [-0.57, 0xc98643]]) {
    clay.ball([x, colour === 0xc98643 ? 1.03 : 0.96, 0.32], [0.16, 0.06, 0.16], colour);
    clay.ball([x + 0.04, colour === 0xc98643 ? 1.08 : 1.01, 0.36], 0.024, 0x4a2415);
    clay.ball([x - 0.05, colour === 0xc98643 ? 1.08 : 1.01, 0.33], 0.024, 0x4a2415);
  }
  clay.turned([[0, 0], [0.13, 0], [0.2, 0.13], [0.21, 0.15], [0, 0.15]], 0x5aa0d0, { at: [0.12, 0.92, 0.3] });
  for (let bun = 0; bun < 5; bun++) {
    const angle = (bun / 5) * Math.PI * 2;
    clay.ball([0.12 + Math.cos(angle) * 0.1, 1.1, 0.3 + Math.sin(angle) * 0.1], [0.085, 0.075, 0.085], 0xe2a55f);
  }
  clay.turned([[0, 0], [0.2, 0], [0.21, 0.04], [0, 0.045]], CREAM, { at: [0.68, 0.92, 0.3] });
  clay.turned([[0, 0], [0.17, 0], [0.175, 0.13], [0.12, 0.19], [0, 0.2]], 0x6b3a22, { at: [0.68, 0.96, 0.3] });
  snow.ball([0.68, 1.15, 0.3], [0.15, 0.05, 0.15], SNOW);
  clay.ball([0.68, 1.22, 0.3], 0.04, RED);
  for (let bulb = 0; bulb < 9; bulb++) {
    const x = (bulb / 8 - 0.5) * 2.05;
    glow.ball([x, 1.58 - Math.cos((x / 1.03) * Math.PI / 2) * 0.09, 0.86], 0.042, BULBS[bulb % 4]);
  }
}

function workshop({ clay, snow, glow }, random) {
  const width = 3.8;
  const front = 1.45;
  clay.block([0, 1.0, 0], [width, 2.1, 2.8], 0.14, 0xf0d9b5);
  for (const x of [-1.83, 1.83]) {
    clay.worm([[x, 0, front - 0.02], [x, 2.05, front - 0.02]], [0.13], DARK_WOOD);
  }
  clay.block([0, 0.16, 0.05], [width + 0.25, 0.32, 3.0], 0.12, STONE);
  gable(clay, front);
  roof(clay, snow);
  door(clay, snow, glow, front);
  for (const side of [1, -1]) {
    windowBox(clay, snow, glow, side * 1.2, front);
  }
  glow.ball([0, 2.78, front + 0.04], [0.24, 0.24, 0.05], LAMPLIGHT);
  clay.ring([0, 2.78, front + 0.07], 0.25, 0.05, DARK_WOOD);
  clay.block([0, 2.78, front + 0.09], [0.045, 0.46, 0.04], 0.015, DARK_WOOD);
  clay.block([0, 2.78, front + 0.09], [0.46, 0.045, 0.04], 0.015, DARK_WOOD);
  chimney(clay, snow, random);
  roofLights(glow, front);
}

const EAVES = 2.02;
const RIDGE = 3.72;
const HALF = 2.2;
const SLOPE = Math.atan2(RIDGE - EAVES, HALF);
const SLOPE_LENGTH = Math.hypot(RIDGE - EAVES, HALF);

function gable(clay, front) {
  const rows = 9;
  for (let row = 0; row < rows; row++) {
    const y = 1.98 + row * 0.18;
    const width = 3.7 * (1 - (y - 1.9) / 1.75);
    clay.block([0, y, front - 0.12], [Math.max(0.2, width), 0.2, 0.24], 0.05, row % 2 ? 0xb97845 : 0xc78a55);
  }
}

function roof(clay, snow) {
  for (const side of [1, -1]) {
    const centre = [side * HALF / 2, (EAVES + RIDGE) / 2, 0.05];
    clay.block(centre, [SLOPE_LENGTH + 0.25, 0.2, 3.5], 0.09, RED, { rot: [0, 0, -side * SLOPE] });
    const lift = 0.15;
    snow.block([centre[0] + side * Math.sin(SLOPE) * lift - side * 0.06, centre[1] + Math.cos(SLOPE) * lift + 0.04, 0.05], [SLOPE_LENGTH + 0.05, 0.24, 3.36], 0.115, SNOW, { rot: [0, 0, -side * SLOPE], lump: 0.05 });
    for (let drip = 0; drip < 9; drip++) {
      const size = 0.13 + Math.sin(drip * 2.1 + side) * 0.035;
      snow.ball([side * (HALF - 0.02), EAVES + 0.12, -1.5 + drip * 0.39], [0.14, size * 1.25, 0.23], SNOW);
    }
    for (let drip = 0; drip < 7; drip++) {
      const t = (drip + 0.3) / 7;
      snow.ball([side * HALF * (1 - t), EAVES + (RIDGE - EAVES) * t + 0.16, 1.72], [0.21, 0.14 + Math.sin(drip * 1.7) * 0.03, 0.09], SNOW);
    }
  }
  snow.worm([[0, RIDGE + 0.14, -1.6], [0, RIDGE + 0.18, 0], [0, RIDGE + 0.14, 1.68]], [0.19], SNOW, { lump: 0.03 });
}

function door(clay, snow, glow, front) {
  clay.block([0, 0.86, front + 0.03], [1.02, 1.52, 0.16], 0.07, DARK_WOOD);
  clay.block([0, 0.84, front + 0.1], [0.82, 1.36, 0.12], 0.05, 0x2c7a4b);
  for (const x of [-0.27, 0, 0.27]) {
    clay.block([x, 0.84, front + 0.155], [0.225, 1.24, 0.05], 0.022, 0x34875a);
  }
  clay.ball([0.3, 0.8, front + 0.21], 0.05, GOLD);
  clay.fluff([0, 1.12, front + 0.21], 0.17, 0.062, 12, 0x1f6b3b, -Math.PI / 2);
  for (let berry = 0; berry < 6; berry++) {
    const angle = (berry / 6) * Math.PI * 2 + 0.3;
    clay.ball([Math.cos(angle) * 0.17, 1.12 + Math.sin(angle) * 0.17, front + 0.27], 0.026, RED);
  }
  clay.ball([0.07, 0.95, front + 0.28], [0.075, 0.05, 0.03], RED, { rot: [0, 0, 0.4] });
  clay.ball([-0.07, 0.95, front + 0.28], [0.075, 0.05, 0.03], RED, { rot: [0, 0, -0.4] });
  clay.block([0, 0.1, front + 0.4], [1.3, 0.18, 0.6], 0.07, STONE);
  clay.block([0, 1.72, front + 0.24], [1.35, 0.12, 0.55], 0.05, RED, { rot: [0.22, 0, 0] });
  snow.block([0, 1.82, front + 0.23], [1.32, 0.13, 0.5], 0.06, SNOW, { rot: [0.22, 0, 0], lump: 0.02 });
  for (const side of [1, -1]) {
    glow.ball([side * 0.63, 1.38, front + 0.18], [0.07, 0.09, 0.07], LAMPLIGHT);
    clay.turned([[0, 0], [0.1, 0], [0.03, 0.09], [0, 0.1]], DARK_WOOD, { at: [side * 0.63, 1.46, front + 0.18] });
  }
}

function windowBox(clay, snow, glow, x, front) {
  clay.block([x, 1.18, front + 0.02], [0.82, 0.86, 0.12], 0.05, DARK_WOOD);
  glow.block([x, 1.18, front + 0.075], [0.64, 0.68, 0.05], 0.02, LAMPLIGHT, { lump: 0 });
  clay.block([x, 1.18, front + 0.11], [0.05, 0.68, 0.05], 0.02, DARK_WOOD);
  clay.block([x, 1.18, front + 0.11], [0.64, 0.05, 0.05], 0.02, DARK_WOOD);
  clay.block([x, 0.71, front + 0.12], [0.92, 0.12, 0.26], 0.045, RED);
  snow.ball([x, 0.78, front + 0.14], [0.42, 0.055, 0.11], SNOW);
}

function chimney(clay, snow, random) {
  for (let row = 0; row < 9; row++) {
    for (let brick = 0; brick < 2; brick++) {
      const shift = row % 2 ? 0.07 : -0.07;
      clay.block([1.18 + brick * 0.33 + shift * 0.5, 2.25 + row * 0.2, -0.3], [0.33, 0.19, 0.6], 0.05, random() > 0.5 ? 0xb5523c : 0xa4452f);
    }
  }
  snow.ball([1.35, 4.02, -0.3], [0.42, 0.13, 0.4], SNOW);
}

function roofLights(glow, front) {
  for (const side of [1, -1]) {
    for (let bulb = 0; bulb < 10; bulb++) {
      const t = (bulb + 0.4) / 10;
      const sag = Math.abs(Math.sin(bulb * 1.57)) * 0.05;
      glow.ball([side * HALF * (1 - t) * 1.0, EAVES + (RIDGE - EAVES) * t - 0.17 - sag, front + 0.36], 0.055, BULBS[(bulb + (side > 0 ? 0 : 2)) % 4]);
    }
  }
}

/** A big, shiny honey print with one honey drip beside it. */
function pawprint({ clay, ice }) {
  const honey = 0xe09a1f;
  ice.ball([0, 0.03, 0], [0.17, 0.03, 0.14], honey, { lump: 0 });
  for (const [x, z] of [[-0.17, -0.13], [-0.06, -0.21], [0.07, -0.21], [0.18, -0.13]]) {
    ice.ball([x, 0.03, z], [0.055, 0.025, 0.065], honey, { lump: 0 });
  }
  ice.ball([0.36, 0.025, 0.1], [0.05, 0.02, 0.05], honey, { lump: 0 });
  clay.ball([0, 0.0, 0], [0.3, 0.02, 0.28], 0xcfd8ea, { lump: 0 });
}
