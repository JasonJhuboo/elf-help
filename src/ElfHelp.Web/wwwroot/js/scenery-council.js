// The council fire, the secret bakery and Santa's sleigh. Each builder draws one prop about its own origin.
import { BULBS, CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, RED, SNOW, STONE, WOOD } from './paint.js';
import { reindeerHead } from './scenery-ridge.js';

const BRICK = [0xb5583f, 0xa44c37, 0xc4684a];
const COPPER = 0xd58a4e;
const COOKIE = 0xd89a54;
const CHOCOLATE = 0x4a2415;
const COAT = 0xa87446;
const SCARVES = [0x2f6fbd, 0xc9282d, 0xe0a526, 0x2f8f4e];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const COUNCIL = {
  CouncilFire: councilFire,
  LogSeat: logSeat,
  ClueBoard: clueBoard,
  Sleigh: sleigh,
  ReindeerTeam: reindeerTeam,
  FlourLift: flourLift,
  GreatOven: greatOven,
  BakingShelf: bakingShelf,
  MixingTable: mixingTable,
};

function councilFire({ clay, glow }) {
  clay.ball([0, 0, 0], [0.95, 0.06, 0.9], 0x6b5a5e, { lump: 0.02 });
  for (let stone = 0; stone < 11; stone++) {
    const angle = (stone / 11) * Math.PI * 2;
    clay.ball([Math.cos(angle) * 0.85, 0.1, Math.sin(angle) * 0.8], [0.22, 0.17, 0.2], stone % 2 ? STONE : 0x8b91a2, { rot: [0, angle, 0], lump: 0.04 });
  }
  for (let log = 0; log < 5; log++) {
    const angle = (log / 5) * Math.PI * 2 + 0.3;
    clay.worm([[Math.cos(angle) * 0.55, 0.12, Math.sin(angle) * 0.55], [Math.cos(angle) * 0.08, 0.62, Math.sin(angle) * 0.08]], [0.1, 0.08], DARK_WOOD);
  }
  for (const [x, z, wide, tall, colour] of [[0, -0.05, 0.36, 1.25, 0xff7a2e], [-0.2, 0.1, 0.24, 0.85, 0xff8f3a], [0.22, 0.08, 0.24, 0.95, 0xff8f3a], [0.02, 0.22, 0.2, 0.7, 0xffd75c]]) {
    glow.turned([[0, 0], [wide, 0.12 * tall], [wide * 0.85, 0.35 * tall], [wide * 0.35, 0.72 * tall], [0, tall]], colour, { at: [x, 0.2, z], lump: 0.03 });
  }
}

function logSeat({ clay, snow }) {
  clay.worm([[-1.1, 0.24, 0], [0, 0.26, 0.04], [1.1, 0.24, 0]], [0.25, 0.27, 0.24], WOOD, { lump: 0.03 });
  for (const side of [1, -1]) {
    clay.ball([side * 1.28, 0.25, 0], [0.05, 0.19, 0.19], PALE_WOOD);
  }
  snow.ball([0, 0.02, 0], [1.5, 0.1, 0.5], SNOW);
}

/** Papers pinned on a board, with red string from one to the next. */
function clueBoard({ clay, snow }) {
  for (const side of [1, -1]) {
    clay.worm([[side * 1.0, 0, 0.08], [side * 0.92, 2.35, -0.08]], [0.07, 0.06], DARK_WOOD);
  }
  clay.block([0, 1.4, 0], [2.3, 1.5, 0.1], 0.04, WOOD);
  clay.block([0, 1.4, 0.04], [2.12, 1.32, 0.08], 0.03, 0xd9a871);
  const pins = [[-0.75, 1.72], [-0.15, 1.62], [0.6, 1.76], [-0.6, 1.1], [0.1, 1.02], [0.72, 1.14]];
  pins.forEach(([x, y], index) => {
    clay.block([x, y, 0.1], [0.42, 0.34, 0.02], 0.008, CREAM, { rot: [0, 0, Math.sin(index * 5) * 0.12], lump: 0 });
    clay.worm([[x - 0.12, y - 0.02, 0.12], [x + 0.12, y - 0.01, 0.12]], [0.014], 0x3b4a7a, { lump: 0 });
    clay.ball([x, y + 0.12, 0.13], 0.035, RED);
  });
  for (const [from, to] of [[0, 1], [1, 2], [1, 3], [1, 4], [2, 5], [4, 5]]) {
    clay.worm([[pins[from][0], pins[from][1] + 0.12, 0.15], [pins[to][0], pins[to][1] + 0.12, 0.15]], [0.012], RED, { lump: 0 });
  }
  snow.block([0, 2.2, 0], [2.35, 0.13, 0.22], 0.06, SNOW, { lump: 0.03 });
}

/** Faces along +x. */
export function sleigh({ clay, snow, glow }) {
  for (const z of [0.52, -0.52]) {
    clay.worm([[-1.15, 0.1, z], [0.3, 0.08, z], [1.05, 0.12, z], [1.35, 0.42, z], [1.15, 0.62, z]], [0.055], GOLD);
    for (const x of [-0.7, 0.45]) {
      clay.worm([[x, 0.1, z], [x, 0.42, z * 0.8]], [0.04], GOLD);
    }
  }
  clay.block([-0.1, 0.55, 0], [2.0, 0.34, 1.1], 0.14, RED);
  clay.block([-1.0, 0.95, 0], [0.24, 0.95, 1.1], 0.1, RED, { rot: [0, 0, 0.18] });
  clay.block([0.92, 0.82, 0], [0.2, 0.6, 1.05], 0.09, RED, { rot: [0, 0, -0.35] });
  for (const z of [0.55, -0.55]) {
    clay.worm([[-1.12, 1.35, z], [-0.7, 0.86, z], [0.2, 0.76, z], [0.95, 1.08, z]], [0.06], GOLD);
    clay.block([-0.25, 0.66, z * 0.96], [1.5, 0.3, 0.08], 0.04, 0xa01d25);
  }
  clay.block([-0.1, 0.78, 0], [0.62, 0.2, 0.9], 0.08, 0x3a8a5c);
  clay.ball([-0.72, 1.35, 0], [0.42, 0.55, 0.48], 0x8a5a34, { lump: 0.05 });
  clay.block([-0.62, 1.85, 0.16], [0.28, 0.28, 0.28], 0.04, 0x2f6fbd, { rot: [0.2, 0.4, 0.1] });
  clay.block([-0.84, 1.86, -0.14], [0.3, 0.3, 0.26], 0.04, 0x2f8f4e, { rot: [0.1, -0.3, -0.2] });
  for (let bulb = 0; bulb < 7; bulb++) {
    glow.ball([-0.75 + bulb * 0.24, 0.74, 0.6], 0.045, BULBS[bulb % 4]);
  }
  snow.ball([0, 0, 0], [0.01, 0.01, 0.01], SNOW);
}

/** Two pairs of reindeer in harness, the front one carrying Pip's lantern. */
export function reindeerTeam({ clay, glow }) {
  [[-0.75, 0.42], [-0.75, -0.42], [0.75, 0.42], [0.75, -0.42]].forEach(([x, z], index) => {
    reindeerHead(clay, [x, 0, z], Math.PI / 2, SCARVES[index]);
    for (const [along, across, bend] of [[-0.02, 0.15, 0.06], [-0.02, -0.15, -0.04], [-0.55, 0.15, -0.05], [-0.55, -0.15, 0.07]]) {
      clay.worm([[x + along, 0.62, z + across], [x + along + bend, 0.3, z + across], [x + along, 0.05, z + across]], [0.085, 0.055, 0.05], COAT);
      clay.ball([x + along, 0.05, z + across], [0.075, 0.055, 0.06], 0x4a2c22);
    }
    clay.ball([x - 0.76, 0.86, z], [0.1, 0.09, 0.08], CREAM);
    clay.ring([x - 0.22, 0.74, z], 0.33, 0.035, RED, { rot: [0, Math.PI / 2, 0] });
  });
  clay.worm([[-2.1, 0.7, 0], [-0.6, 0.72, 0], [1.0, 0.86, 0]], [0.028], GOLD, { lump: 0 });
  glow.ball([1.42, 1.0, 0.42], [0.11, 0.14, 0.11], LAMPLIGHT);
  clay.ring([1.42, 1.17, 0.42], 0.07, 0.02, GOLD);
}

/** A wooden platform on a rope, with a sign nobody can miss. */
function flourLift({ clay, snow }) {
  clay.block([0, 0.07, 0], [1.5, 0.14, 1.3], 0.05, PALE_WOOD);
  for (let plank = -2; plank <= 2; plank++) {
    clay.block([plank * 0.28, 0.15, 0], [0.25, 0.05, 1.22], 0.02, plank % 2 ? WOOD : PALE_WOOD);
  }
  for (const side of [1, -1]) {
    clay.worm([[side * 0.72, 0.1, -0.55], [side * 0.7, 2.25, -0.55]], [0.065], DARK_WOOD);
  }
  clay.worm([[-0.8, 2.25, -0.55], [0.8, 2.25, -0.55]], [0.075], DARK_WOOD);
  clay.ring([0, 2.05, -0.5], 0.17, 0.05, GOLD);
  clay.worm([[0.14, 2.0, -0.5], [0.13, 0.2, -0.5]], [0.025], 0xe5cf9e, { lump: 0 });
  clay.worm([[-0.15, 2.0, -0.5], [-0.42, 0.9, -0.48]], [0.025], 0xe5cf9e, { lump: 0 });
  clay.block([-0.42, 1.4, -0.46], [0.62, 0.42, 0.06], 0.025, CREAM, { rot: [0, 0, 0.06] });
  for (let bun = 0; bun < 7; bun++) {
    clay.ball([-0.63 + (bun % 4) * 0.13 + (bun > 3 ? 0.06 : 0), bun > 3 ? 1.32 : 1.47, -0.42], [0.052, 0.045, 0.02], COOKIE, { lump: 0 });
  }
  clay.ball([0.45, 0.42, -0.2], [0.24, 0.3, 0.2], CREAM, { lump: 0.04 });
  snow.block([0, 2.35, -0.55], [1.6, 0.09, 0.18], 0.04, SNOW);
}

/** Brick, round and roaring: the warmest thing at the North Pole. */
function greatOven({ clay, glow }) {
  clay.turned([[0, 0], [1.5, 0], [1.52, 0.9], [1.35, 1.6], [0.8, 2.15], [0, 2.35]], BRICK[1], { lump: 0.03 });
  for (let row = 0; row < 7; row++) {
    const y = 0.16 + row * 0.27;
    const radius = [1.5, 1.52, 1.52, 1.5, 1.42, 1.28, 1.08][row];
    for (let brick = 0; brick < 13; brick++) {
      const angle = ((brick + (row % 2) * 0.5) / 13 - 0.5) * Math.PI * 1.05;
      if (Math.abs(angle) > 0.5 || row > 4) {
        clay.block([Math.sin(angle) * radius, y, Math.cos(angle) * radius], [0.33, 0.22, 0.12], 0.04, BRICK[(brick + row) % 3], { rot: [0, angle, 0] });
      }
    }
  }
  clay.block([0, 2.65, -0.2], [0.75, 1.1, 0.65], 0.08, BRICK[0]);
  clay.ball([0, 0.72, 1.4], [0.68, 0.62, 0.16], 0x2a1a24, { lump: 0 });
  for (let stone = 0; stone < 9; stone++) {
    const angle = (stone / 8) * Math.PI;
    clay.ball([Math.cos(angle) * 0.74, 0.68 + Math.sin(angle) * 0.68, 1.5], [0.16, 0.14, 0.13], CREAM, { lump: 0.03 });
  }
  for (const [x, tall] of [[-0.3, 0.55], [0, 0.8], [0.3, 0.6]]) {
    glow.turned([[0, 0], [0.17, 0.08], [0.13, tall * 0.5], [0, tall]], x ? 0xff8f3a : 0xffd75c, { at: [x, 0.3, 1.52] });
  }
  clay.block([0, 0.2, 1.62], [1.7, 0.14, 0.45], 0.05, STONE);
  clay.block([0, 1.62, 1.42], [1.5, 0.11, 0.35], 0.04, WOOD, { rot: [0.1, 0, 0] });
  for (const x of [-0.45, 0, 0.45]) {
    cookie(clay, [x, 1.76, 1.5], 0.15);
  }
}

function cookie(clay, [x, y, z], size) {
  clay.ball([x, y, z], [size, size * 0.35, size], COOKIE);
  for (const [dx, dz] of [[0.4, 0.3], [-0.35, 0.35], [0.05, 0.6]]) {
    clay.ball([x + dx * size, y + size * 0.3, z + dz * size], size * 0.16, CHOCOLATE, { lump: 0 });
  }
}

function bakingShelf({ clay, glow }) {
  clay.block([0, 1.25, -0.12], [1.9, 2.5, 0.12], 0.04, DARK_WOOD);
  for (const side of [1, -1]) {
    clay.block([side * 0.93, 1.25, 0.05], [0.11, 2.5, 0.5], 0.04, WOOD);
  }
  for (const y of [0.12, 0.85, 1.55, 2.3]) {
    clay.block([0, y, 0.05], [1.85, 0.09, 0.5], 0.03, PALE_WOOD);
  }
  for (const [x, colour] of [[-0.6, 0xe58a7a], [-0.2, 0x8fd6e8], [0.2, 0xf2b632], [0.6, 0x8fbf8a]]) {
    clay.turned([[0, 0], [0.15, 0], [0.16, 0.25], [0.11, 0.34], [0, 0.35]], colour, { at: [x, 1.6, 0.08] });
    clay.ball([x, 1.97, 0.08], [0.12, 0.05, 0.12], WOOD);
  }
  for (const x of [-0.6, -0.2, 0.2, 0.6]) {
    cookie(clay, [x, 0.95, 0.12], 0.16);
  }
  clay.ball([-0.45, 0.4, 0.08], [0.32, 0.27, 0.22], CREAM, { lump: 0.04 });
  clay.ball([0.4, 0.38, 0.08], [0.3, 0.25, 0.22], CREAM, { lump: 0.04 });
  for (let bulb = 0; bulb < 6; bulb++) {
    glow.ball([-0.8 + bulb * 0.32, 2.45 - Math.sin((bulb / 5) * Math.PI) * 0.08, 0.32], 0.05, BULBS[bulb % 4]);
  }
}

/** The bowl for the Wake-Up Cookie, and two jugs with no marks on them. */
function mixingTable({ clay, glow }) {
  clay.block([0, 0.85, 0], [2.2, 0.14, 1.15], 0.06, PALE_WOOD);
  for (const x of [-0.92, 0.92]) {
    for (const z of [-0.4, 0.4]) {
      clay.worm([[x, 0, z], [x, 0.8, z]], [0.08, 0.07], WOOD);
    }
  }
  clay.turned([[0, 0], [0.22, 0], [0.42, 0.22], [0.48, 0.36], [0.43, 0.36], [0, 0.28]], 0x5aa0d0, { at: [-0.1, 0.93, 0] });
  clay.ball([-0.1, 1.23, 0], [0.38, 0.09, 0.38], 0xf0d9a4, { lump: 0.04 });
  clay.worm([[0.02, 1.2, 0.05], [0.36, 1.72, 0.0]], [0.045, 0.035], WOOD);
  for (const [x, size] of [[0.62, 1.15], [0.93, 0.82]]) {
    clay.turned([[0, 0], [0.13 * size, 0], [0.16 * size, 0.18 * size], [0.1 * size, 0.36 * size], [0.13 * size, 0.44 * size], [0, 0.4 * size]], COPPER, { at: [x, 0.92, 0.1] });
    clay.ring([x + 0.15 * size, 1.14, 0.1], 0.09 * size, 0.022, COPPER);
  }
  clay.worm([[-0.95, 1.0, 0.3], [-0.5, 1.0, 0.42]], [0.075], WOOD);
  clay.ball([-0.85, 0.94, -0.2], [0.24, 0.05, 0.2], CREAM);
  glow.ball([-0.75, 1.12, -0.32], [0.06, 0.12, 0.06], LAMPLIGHT);
  clay.ball([-0.75, 0.97, -0.32], [0.1, 0.05, 0.1], NIGHT);
}
