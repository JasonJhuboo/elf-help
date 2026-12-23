// Reindeer Ridge and the stables, modelled in clay. Each builder draws one prop about its own origin.
import { CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, RED, SNOW, STONE, WOOD } from './paint.js';
import { sparkles } from './scenery-forest.js';

const HAY = 0xf0ae4c;
const PALE_HAY = 0xffd58a;
const ROCK = 0x7d86a3;
const SCARVES = [0xc9282d, 0xe0a526, 0x2f8f4e, 0x2f6fbd];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const RIDGE = {
  StableBlock: stableBlock,
  TunnelMouth: tunnelMouth,
  SnowPeak: snowPeak,
  Haystack: haystack,
  Hoofprints: hoofprints,
  Trough: trough,
  Stalls: kit => stalls(kit, [0, 0, 1, 1, 2, 2, 3, 3]),
  MuddledStalls: kit => stalls(kit, [2, 0, 3, 2, 1, 3, 0, 1]),
  HayBale: kit => hayBale(kit, 0),
  FloatingHay: floatingHay,
  HarnessRack: harnessRack,
};

function stableBlock({ clay, snow, glow }) {
  clay.block([0, 0.95, 0], [5.2, 1.95, 2.6], 0.1, 0x9b3f35);
  for (let plank = 0; plank < 14; plank++) {
    clay.block([-2.42 + plank * 0.372, 0.95, 1.31], [0.34, 1.9, 0.06], 0.025, plank % 2 ? 0xb04a3d : 0xa24338);
  }
  for (const side of [1, -1]) {
    clay.block([0, 2.4, side * 0.78], [5.7, 0.16, 1.95], 0.07, DARK_WOOD, { rot: [side * 0.6, 0, 0] });
    snow.block([0, 2.53, side * 0.76], [5.6, 0.18, 1.8], 0.08, SNOW, { rot: [side * 0.6, 0, 0], lump: 0.04 });
  }
  clay.block([0, 1.2, 1.36], [1.5, 2.1, 0.1], 0.05, CREAM);
  clay.block([0, 1.1, 1.39], [1.2, 1.95, 0.1], 0.04, NIGHT);
  for (const side of [1, -1]) {
    clay.placed([side * 1.02, 0, 1.52], side * -0.35, 1, door => {
      door.block([0, 1.0, 0], [0.62, 1.85, 0.08], 0.03, PALE_WOOD);
      door.block([0, 1.0, 0.05], [0.09, 1.95, 0.04], 0.015, CREAM, { rot: [0, 0, side * 0.32] });
    });
    glow.ball([side * 1.95, 1.2, 1.35], [0.28, 0.28, 0.05], LAMPLIGHT);
    clay.ring([side * 1.95, 1.2, 1.38], 0.3, 0.055, CREAM);
    clay.block([side * 1.95, 1.2, 1.39], [0.05, 0.56, 0.05], 0.015, CREAM);
  }
  clay.ring([0, 2.42, 1.5], 0.2, 0.055, GOLD);
  snow.ball([0, 0, 0.3], [3.0, 0.2, 1.7], SNOW, { lump: 0.05 });
}

/** A hole in the mountain with a stone arch and a badly spelt sign. */
function tunnelMouth({ clay, snow }) {
  for (const [x, y, z, size] of [[0, 1.3, -1.6, 2.2], [-1.8, 0.7, -0.9, 1.35], [1.8, 0.75, -1.0, 1.4], [0.6, 2.4, -2.0, 1.5]]) {
    clay.ball([x, y, z], [size, size, size * 0.8], ROCK, { lump: 0.1 });
    snow.ball([x, y + size * 0.52, z + 0.05], [size * 0.86, size * 0.55, size * 0.7], SNOW, { lump: 0.07 });
  }
  clay.ball([0, 0.75, 0.12], [0.98, 1.2, 0.3], 0x171a33);
  for (let stone = 0; stone < 9; stone++) {
    const angle = (stone / 8) * Math.PI;
    clay.ball([Math.cos(angle) * 1.08, 0.7 + Math.sin(angle) * 1.22, 0.32], [0.27, 0.25, 0.26], stone % 2 ? STONE : 0x8b91a2, { rot: [0, 0, angle], lump: 0.05 });
  }
  clay.ball([1.1, 0.25, 0.34], [0.3, 0.34, 0.28], STONE, { lump: 0.05 });
  clay.ball([-1.1, 0.25, 0.34], [0.3, 0.34, 0.28], STONE, { lump: 0.05 });
  clay.worm([[-1.75, 0, 0.85], [-1.7, 1.15, 0.85]], [0.07, 0.06], DARK_WOOD);
  clay.block([-1.7, 1.05, 0.92], [0.95, 0.5, 0.08], 0.035, PALE_WOOD, { rot: [0, 0, 0.12] });
  for (const [y, width] of [[1.15, 0.6], [1.02, 0.7], [0.9, 0.5]]) {
    clay.worm([[-1.7 - width / 2, y - width * 0.06, 0.975], [-1.7, y + 0.025, 0.975], [-1.7 + width / 2, y + width * 0.06, 0.975]], [0.022], DARK_WOOD, { lump: 0 });
  }
}

function snowPeak({ clay, snow }) {
  clay.turned([[0, 0], [4.2, 0], [3.0, 1.6], [1.7, 3.6], [0.6, 5.4], [0, 5.9]], ROCK, { at: [0, -0.8, 0], lump: 0.3 });
  snow.turned([[2.5, 2.4], [2.2, 2.9], [1.5, 4.2], [0.6, 5.6], [0, 6.05]], SNOW, { at: [0, -0.8, 0], lump: 0.28 });
}

function haystack({ clay, snow }, random) {
  clay.turned([[0, 0], [1.05, 0], [1.1, 0.35], [0.9, 0.95], [0.45, 1.45], [0, 1.6]], HAY, { lump: 0.05 });
  for (let straw = 0; straw < 46; straw++) {
    const angle = random() * Math.PI * 2;
    const height = 0.1 + random() * 1.1;
    const reach = 1.12 - height * 0.42;
    clay.worm([[0, 0.16, 0], [0.02, 0, 0.03], [0, -0.17, 0]], [0.016], straw % 2 ? PALE_HAY : 0xcfa23c, { at: [Math.cos(angle) * reach, height, Math.sin(angle) * reach], rot: [random() - 0.5, -angle, 0.35 + random() * 0.3], lump: 0 });
  }
  clay.worm([[0.75, 0, 0.85], [0.62, 1.35, 0.45]], [0.035], WOOD);
  snow.ball([0, 1.5, 0], [0.5, 0.17, 0.46], SNOW, { lump: 0.04 });
}

/** Lots of little cloven prints going all ways. */
function hoofprints({ clay }, random, rise) {
  for (const [turn, bend, size, gap] of [[0.2, 0.25, 0.09, 0.62], [1.25, -0.3, 0.12, 0.7], [2.35, 0.2, 0.08, 0.34], [3.0, -0.2, 0.12, 0.4]]) {
    for (let step = -4; step <= 4; step++) {
      const heading = turn + step * bend * 0.2;
      const side = step % 2 ? 0.13 : -0.13;
      const x = Math.sin(heading) * step * gap + Math.cos(heading) * side;
      const z = Math.cos(heading) * step * gap - Math.sin(heading) * side;
      for (const toe of [1, -1]) {
        const at = [x + Math.cos(heading) * toe * size * 0.5, rise(x, z) + 0.006, z - Math.sin(heading) * toe * size * 0.5];
        clay.ball(at, [size * 0.4, 0.012, size], 0x8496c6, { rot: [0, heading, 0], lump: 0 });
      }
    }
  }
}

function trough({ clay, snow, ice }) {
  clay.block([0, 0.36, 0], [1.4, 0.42, 0.62], 0.08, WOOD);
  clay.block([0, 0.55, 0], [1.24, 0.06, 0.46], 0.02, DARK_WOOD);
  ice.block([0, 0.565, 0], [1.22, 0.05, 0.44], 0.02, 0xb4dcec);
  for (const side of [1, -1]) {
    clay.block([side * 0.55, 0.12, 0], [0.12, 0.3, 0.66], 0.04, DARK_WOOD);
  }
  snow.ball([0, 0, 0], [0.95, 0.12, 0.55], SNOW);
}

/** The heads of the herd, looking out over their doors. */
function stalls({ clay, glow }, scarves) {
  const width = 2.4;
  for (let edge = 0; edge < 5; edge++) {
    const x = (edge - 2) * width;
    clay.block([x, 0.85, 0.05], [0.13, 1.7, 1.7], 0.05, WOOD);
    clay.ball([x, 1.76, 0.85], 0.11, GOLD);
    clay.block([x, 0.85, 0.86], [0.17, 1.75, 0.17], 0.05, DARK_WOOD);
  }
  for (let stall = 0; stall < 4; stall++) {
    const x = (stall - 1.5) * width;
    clay.block([x, 0.5, 0.84], [width - 0.2, 0.86, 0.1], 0.04, PALE_WOOD);
    clay.block([x, 0.95, 0.86], [width - 0.16, 0.11, 0.15], 0.04, DARK_WOOD);
    clay.ball([x, 0.5, 0.91], [0.2, 0.2, 0.035], SCARVES[stall]);
    clay.ball([x, 0.12, 0], [1.0, 0.14, 0.7], HAY, { lump: 0.06 });
    [0.5, -0.5].forEach((side, place) => {
      reindeerHead(clay, [x + side * 1.05, 0, side * 0.16 + 0.2], side * -0.3, SCARVES[scarves[stall * 2 + place]]);
    });
  }
  for (const x of [-2.4, 2.4]) {
    glow.ball([x, 2.12, 0.85], [0.11, 0.15, 0.11], LAMPLIGHT);
    clay.turned([[0, 0], [0.16, 0], [0.05, 0.12], [0, 0.13]], RED, { at: [x, 2.24, 0.85] });
    clay.worm([[x, 1.8, 0.85], [x, 2.0, 0.85]], [0.03], DARK_WOOD);
  }
}

export function reindeerHead(clay, at, turn, scarf) {
  const coat = 0xa87446;
  clay.placed(at, turn, 1, deer => {
    deer.ball([0, 0.72, -0.25], [0.3, 0.32, 0.48], coat);
    deer.worm([[0, 0.8, 0], [0, 1.08, 0.2], [0, 1.25, 0.28]], [0.2, 0.17, 0.15], coat);
    deer.ring([0, 1.06, 0.19], 0.17, 0.055, scarf, { rot: [Math.PI / 2 - 0.5, 0, 0] });
    deer.ball([0, 1.42, 0.34], [0.2, 0.2, 0.21], coat);
    deer.ball([0, 1.35, 0.53], [0.13, 0.11, 0.15], 0xf0d9b4);
    deer.ball([0, 1.4, 0.67], [0.055, 0.042, 0.036], 0x3a2220);
    for (const side of [1, -1]) {
      deer.ball([side * 0.1, 1.47, 0.51], [0.03, 0.036, 0.022], 0x2b1712, { lump: 0 });
      deer.ball([side * 0.26, 1.47, 0.27], [0.12, 0.05, 0.03], coat, { rot: [0, 0, side * 0.15] });
      deer.worm([[side * 0.08, 1.58, 0.3], [side * 0.18, 1.78, 0.26], [side * 0.3, 1.98, 0.3]], [0.034, 0.03, 0.018], 0xd9b487);
      deer.worm([[side * 0.18, 1.78, 0.26], [side * 0.1, 1.92, 0.3]], [0.026, 0.016], 0xd9b487);
    }
  });
}

function hayBale({ clay }, lift) {
  clay.block([0, 0.36 + lift, 0], [1.1, 0.68, 0.72], 0.1, HAY, { lump: 0.04 });
  for (let row = 0; row < 5; row++) {
    clay.worm([[-0.5, 0, 0], [0, 0.02, 0.02], [0.5, 0, 0]], [0.018], PALE_HAY, { at: [0, 0.12 + row * 0.12 + lift, 0.36], lump: 0.01 });
  }
  for (const x of [-0.28, 0.28]) {
    clay.ring([x, 0.36 + lift, 0], 0.36, 0.022, RED, { rot: [0, Math.PI / 2, 0], scale: [1.03, 0.97, 1] });
  }
}

/** The bale in the air, and the letter it was hiding. */
function floatingHay(kit, random) {
  hayBale(kit, 1.1);
  sparkles(kit, random, 18, [0.6, 0.45, 0.4], 0.95);
  kit.clay.block([0, 0.03, 0.05], [0.46, 0.025, 0.32], 0.01, CREAM, { rot: [0, 0.3, 0], lump: 0 });
  for (const row of [-0.07, 0, 0.07]) {
    kit.clay.block([0, 0.046, 0.05 + row], [0.32, 0.008, 0.018], 0.004, 0x3b4a7a, { rot: [0, 0.3, 0], lump: 0 });
  }
}

function harnessRack({ clay }) {
  for (const x of [-0.6, 0.6]) {
    clay.worm([[x, 0, 0], [x, 1.5, 0]], [0.06, 0.05], DARK_WOOD);
    clay.block([x, 0.04, 0], [0.14, 0.09, 0.6], 0.03, DARK_WOOD);
  }
  clay.worm([[-0.7, 1.4, 0], [0.7, 1.4, 0]], [0.05], WOOD);
  [-0.38, 0, 0.38].forEach((x, index) => {
    clay.ring([x, 1.08, 0.08], 0.26, 0.045, SCARVES[index], { scale: [0.75, 1.15, 1] });
    for (const [dx, y] of [[-0.15, 0.93], [0, 0.78], [0.15, 0.93]]) {
      clay.ball([x + dx, y, 0.14], 0.05, GOLD);
    }
  });
}
