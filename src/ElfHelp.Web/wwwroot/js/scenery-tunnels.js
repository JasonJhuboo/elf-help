// The troll tunnels, modelled in clay. Each builder draws one prop about its own origin.
import { CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, RED, STONE, WOOD } from './paint.js';

const IRON = 0x6d7489;
const RAIL = 0xb9c2d4;
const ROCK = 0x6f6a8a;
const DARK_ROCK = 0x57527a;
const CRYSTALS = [0x4fc3d9, 0x8f7be8, 0x5fd6a4];
const SOCKS = [RED, 0x2f8f4e, GOLD, 0x7d4fb0, 0x2f6fbd, 0xe58a4a];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const TUNNELS = {
  TrollDoor: kit => trollDoor(kit, false),
  TrollDoorOpen: kit => trollDoor(kit, true),
  GlowCrystals: glowCrystals,
  WallTorch: wallTorch,
  Stalagmites: stalagmites,
  TurnipPile: turnipPile,
  SledgeGrooves: sledgeGrooves,
  Bathtub: bathtub,
  BrokenLine: kit => mineLine(kit, true),
  MendedLine: kit => mineLine(kit, false),
  Minecart: ({ clay }) => minecart(clay),
  SockLine: sockLine,
  TrollTable: trollTable,
};

/** A round door for wide people. */
function trollDoor({ clay, glow }, isOpen) {
  clay.ball([0, 1.05, -0.12], [1.02, 1.12, 0.16], isOpen ? NIGHT : DARK_WOOD, { lump: 0 });
  for (let stone = 0; stone < 11; stone++) {
    const angle = -0.35 + (stone / 10) * (Math.PI + 0.7);
    clay.ball([Math.cos(angle) * 1.16, 1.05 + Math.sin(angle) * 1.24, 0.02], [0.27, 0.24, 0.24], stone % 2 ? STONE : 0x858aa0, { rot: [0, 0, angle], lump: 0.05 });
  }
  clay.placed(isOpen ? [-0.98, 0, 0.1] : [-0.98, 0, 0.02], isOpen ? -2.75 : 0, 1, door => {
    for (let plank = 0; plank < 5; plank++) {
      const x = 0.2 + plank * 0.39;
      const tall = 2 * Math.sqrt(Math.max(0.1, 1 - ((x - 0.98) / 1.12) ** 2)) * 1.02;
      door.block([x, 1.05, 0], [0.37, tall, 0.12], 0.05, plank % 2 ? WOOD : PALE_WOOD, { lump: 0.02 });
    }
    for (const y of [0.62, 1.45]) {
      door.block([0.85, y, 0.08], [1.5, 0.11, 0.05], 0.02, IRON);
    }
    door.ring([1.6, 1.02, 0.12], 0.11, 0.03, GOLD);
    door.block([0.95, 1.05, 0.1], [0.62, 0.3, 0.04], 0.02, CREAM, { rot: [0, 0, -0.08] });
    for (const row of [0.05, -0.05]) {
      door.worm([[0.72, 1.07 + row, 0.13], [0.95, 1.05 + row, 0.13], [1.18, 1.03 + row, 0.13]], [0.014], DARK_WOOD, { lump: 0 });
    }
  });
  glow.ball([1.5, 1.75, 0.25], [0.11, 0.15, 0.11], LAMPLIGHT);
  clay.turned([[0, 0], [0.16, 0], [0.05, 0.12], [0, 0.13]], RED, { at: [1.5, 1.88, 0.25] });
}

function glowCrystals({ clay, glow, ice }, random) {
  clay.ball([0, 0.08, 0], [0.62, 0.2, 0.5], ROCK, { lump: 0.07 });
  for (const [x, z, tall, lean] of [[0, 0, 1.15, 0.05], [0.28, 0.12, 0.75, -0.35], [-0.27, 0.08, 0.85, 0.32], [0.08, 0.28, 0.5, -0.1], [-0.12, -0.24, 0.7, 0.15]]) {
    const colour = CRYSTALS[Math.floor(random() * 3)];
    const wide = 0.09 + tall * 0.07;
    ice.turned([[0, 0], [wide, 0.02], [wide * 1.1, tall * 0.7], [0, tall]], colour, { at: [x, 0.1, z], rot: [0.1, 0, lean], lump: 0 });
    glow.ball([x - Math.sin(lean) * tall * 0.5, 0.1 + tall * 0.5, z + wide], [0.025, tall * 0.2, 0.02], 0x9fe8ff, { rot: [0.1, 0, lean], lump: 0 });
  }
}

function wallTorch({ clay, glow }) {
  clay.block([0, 1.75, 0], [0.22, 0.4, 0.08], 0.03, IRON);
  clay.worm([[0, 1.65, 0.04], [0, 1.72, 0.2], [0, 2.0, 0.26]], [0.05, 0.05, 0.07], DARK_WOOD);
  glow.turned([[0, 0], [0.12, 0.08], [0.09, 0.24], [0, 0.42]], 0xff9a3c, { at: [0, 2.02, 0.26] });
  glow.turned([[0, 0], [0.06, 0.05], [0.04, 0.14], [0, 0.24]], 0xffe58a, { at: [0, 2.04, 0.34] });
}

function stalagmites({ clay }, random) {
  for (const [x, z, tall] of [[0, 0, 1.3], [0.45, 0.15, 0.8], [-0.42, 0.2, 0.65], [0.1, 0.5, 0.45], [-0.2, -0.35, 0.95]]) {
    const wide = 0.15 + tall * 0.17;
    clay.turned([[0, 0], [wide, 0], [wide * 0.7, tall * 0.3], [wide * 0.38, tall * 0.65], [0, tall]], random() > 0.5 ? ROCK : DARK_ROCK, { at: [x, 0, z], lump: 0.05 });
  }
}

function turnipPile({ clay }, random) {
  for (const [x, y, z] of [[-0.3, 0.2, 0.1], [0.12, 0.2, 0.22], [0.42, 0.19, -0.05], [-0.05, 0.2, -0.2], [0.02, 0.5, 0.02], [0.28, 0.46, 0.1]]) {
    const turn = random() * 6;
    clay.ball([x, y, z], [0.21, 0.19, 0.21], 0xf3e6ee, { lump: 0.02 });
    clay.ball([x, y + 0.05, z], [0.205, 0.165, 0.205], 0xb05a9a, { lump: 0.02 });
    for (const lean of [-0.5, 0, 0.5]) {
      clay.worm([[x, y + 0.17, z], [x + Math.sin(turn + lean * 3) * 0.12, y + 0.36, z + Math.cos(turn + lean * 3) * 0.12]], [0.02, 0.04], 0x57a862);
    }
  }
}

/** Where the sledge scraped along the floor. */
function sledgeGrooves({ clay }) {
  for (const side of [-0.36, 0.36]) {
    clay.worm([[side, 0.004, 2.3], [side + 0.05, 0.004, 0.6], [side - 0.04, 0.004, -1], [side, 0.004, -2.4]], [0.05], 0x3f3a5c, { scale: [1, 0.25, 1], lump: 0 });
  }
  for (const [x, z] of [[0.05, 1.2], [-0.1, 0.1], [0.12, -0.9]]) {
    clay.ball([x, 0.015, z], [0.09, 0.012, 0.07], CREAM, { lump: 0 });
  }
}

/** Mrs Claus's own bath: white, with roses, and much too small for Grub. */
function bathtub({ clay, ice }, random) {
  clay.turned([[0, 0.2], [0.62, 0.2], [0.82, 0.45], [0.86, 0.85], [0.92, 0.92], [0.8, 0.93], [0.74, 0.8], [0, 0.78]], 0xf4f6fb, { scale: [1.3, 1, 0.85] });
  ice.turned([[0, 0], [0.76, 0], [0, 0.03]], 0x9fd6ea, { at: [0, 0.8, 0], scale: [1.3, 1, 0.85] });
  for (const [x, z] of [[0.62, 0.4], [-0.62, 0.4], [0.62, -0.4], [-0.62, -0.4]]) {
    clay.ball([x, 0.12, z], [0.11, 0.14, 0.11], GOLD);
  }
  for (const [x, y, z] of [[-0.45, 0.6, 0.7], [0.05, 0.62, 0.76], [0.55, 0.6, 0.67]]) {
    clay.ball([x, y, z], [0.09, 0.09, 0.03], 0xe05a7a);
    clay.ball([x + 0.1, y - 0.06, z], [0.06, 0.03, 0.02], 0x3a9b5c, { rot: [0, 0, -0.5] });
  }
  for (let bubble = 0; bubble < 22; bubble++) {
    const size = 0.07 + random() * 0.1;
    clay.ball([(random() - 0.5) * 1.5, 0.84 + random() * 0.16, (random() - 0.5) * 0.85], size, 0xffffff, { lump: 0 });
  }
  clay.worm([[1.05, 0.85, 0], [1.08, 1.25, 0], [0.92, 1.32, 0], [0.82, 1.22, 0]], [0.05], GOLD);
  clay.ball([-0.7, 1.02, 0.35], [0.12, 0.09, 0.09], GOLD);
  clay.ball([-0.82, 1.09, 0.38], 0.06, GOLD);
}

function sleepers(clay, from, to, tangled) {
  const count = Math.round((to - from) / 0.42);
  for (let index = 0; index <= count; index++) {
    const z = from + index * 0.42;
    clay.block([tangled ? Math.sin(index * 2.3) * 0.25 : 0, 0.04, z], [1.15, 0.08, 0.17], 0.03, index % 2 ? DARK_WOOD : WOOD, { rot: [0, tangled ? Math.sin(index * 1.7) * 0.5 : 0, 0] });
  }
}

/** Rails running along z between two places. */
export function rails(clay, from, to) {
  sleepers(clay, from, to, false);
  for (const side of [-0.36, 0.36]) {
    clay.block([side, 0.13, (from + to) / 2], [0.07, 0.08, to - from + 0.3], 0.025, RAIL);
  }
}

/** The way out through the wall, with the line to it in order or in bits. */
function mineLine({ clay, glow }, isBroken) {
  clay.ball([0, 0.95, -1.98], [0.95, 1.2, 0.12], 0x15162e, { lump: 0 });
  for (const side of [1, -1]) {
    clay.block([side * 0.98, 0.95, -1.88], [0.2, 1.95, 0.22], 0.07, DARK_WOOD, { lump: 0.02 });
  }
  clay.block([0, 2.0, -1.88], [2.4, 0.24, 0.26], 0.08, WOOD, { lump: 0.02 });
  glow.ball([0, 1.72, -1.74], [0.1, 0.14, 0.1], isBroken ? 0xff5a4c : 0x7be08a);
  if (!isBroken) {
    rails(clay, -1.9, 0.75);
    return;
  }
  sleepers(clay, -1.7, 0.6, true);
  for (const [x, z, turn] of [[-0.62, -1.05, 0.7], [0.6, -0.95, -1.0], [-0.72, 0.62, 1.3], [0.5, 0.72, 0.4], [0.1, -1.4, 1.5]]) {
    clay.block([x, 0.13, z], [0.07, 0.08, 0.85], 0.025, RAIL, { rot: [0, turn, 0] });
  }
}

export function minecart(clay) {
  clay.placed([0, 0.16, 0], 0, 1, cart => {
    for (const z of [-0.38, 0.38]) {
      for (const side of [1, -1]) {
        cart.turned([[0, -0.05], [0.2, -0.05], [0.2, 0.05], [0, 0.05]], IRON, { at: [side * 0.38, 0.18, z], rot: [0, 0, Math.PI / 2] });
      }
      cart.worm([[-0.36, 0.18, z], [0.36, 0.18, z]], [0.04], IRON);
    }
    cart.block([0, 0.36, 0], [0.86, 0.12, 1.25], 0.05, DARK_WOOD);
    for (const side of [1, -1]) {
      cart.block([side * 0.45, 0.68, 0], [0.09, 0.6, 1.3], 0.04, 0xb3363a, { rot: [0, 0, side * -0.12] });
      cart.block([0, 0.68, side * 0.63], [0.92, 0.6, 0.09], 0.04, 0xa22e33, { rot: [side * 0.12, 0, 0] });
      cart.block([side * 0.49, 0.98, 0], [0.12, 0.09, 1.42], 0.035, GOLD);
      cart.block([0, 0.98, side * 0.68], [1.06, 0.09, 0.12], 0.035, GOLD);
    }
    cart.ball([0, 0.66, 0.71], [0.15, 0.15, 0.03], CREAM);
    cart.block([0, 0.5, 0], [0.76, 0.12, 1.1], 0.04, 0xd9b98a);
  });
}

function sockLine({ clay }) {
  clay.worm([[-1.7, 2.45, 0.1], [0, 2.2, 0.16], [1.7, 2.45, 0.1]], [0.022], CREAM, { lump: 0 });
  SOCKS.forEach((colour, index) => {
    const x = -1.35 + index * 0.54;
    const y = 2.2 + (x / 1.7) ** 2 * 0.25;
    clay.worm([[x, y - 0.02, 0.18], [x, y - 0.34, 0.2], [x + 0.06, y - 0.46, 0.22], [x + 0.2, y - 0.48, 0.24]], [0.085, 0.085, 0.09, 0.07], colour);
    clay.ring([x, y - 0.06, 0.18], 0.085, 0.03, CREAM, { rot: [Math.PI / 2, 0, 0] });
  });
}

/** Turnip soup for two. */
function trollTable({ clay, glow }) {
  clay.turned([[0, 0], [0.42, 0], [0.26, 0.12], [0.22, 0.42], [0, 0.44]], DARK_ROCK, { lump: 0.04 });
  clay.turned([[0, 0], [0.86, 0], [0.9, 0.06], [0.86, 0.13], [0, 0.14]], STONE, { at: [0, 0.42, 0], lump: 0.03 });
  for (const [x, z] of [[-0.42, 0.18], [0.45, 0.05]]) {
    clay.turned([[0, 0], [0.12, 0], [0.22, 0.13], [0.19, 0.13], [0, 0.09]], 0xc78a55, { at: [x, 0.55, z] });
    clay.turned([[0, 0], [0.18, 0], [0, 0.02]], 0xe0b0d2, { at: [x, 0.66, z] });
  }
  clay.turned([[0, 0], [0.05, 0], [0.05, 0.2], [0, 0.21]], CREAM, { at: [0.02, 0.55, -0.35] });
  glow.turned([[0, 0], [0.035, 0.04], [0, 0.14]], 0xffb84d, { at: [0.02, 0.76, -0.35] });
}
