// The furniture and oddments of the workshop and the cottage.
import { BULBS, CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, PINE, RED, STONE, TEAL, WOOD } from './paint.js';

/** @type {Record<string, import('./scenery.js').Builder>} */
export const INDOOR = {
  ToyMachine: toyMachine,
  Armchair: armchair,
  RockingChair: rockingChair,
  Fireplace: fireplace,
  ChristmasTree: christmasTree,
  Workbench: workbench,
  ToyShelf: toyShelf,
  Rug: rug,
  Doormat: doormat,
  CookiePlate: cookiePlate,
  Crumbs: crumbs,
  TeaTable: teaTable,
  TippedChair: tippedChair,
  Dresser: dresser,
  GlitterWindow: glitterWindow,
  EmptyFrame: emptyFrame,
  KnittingBasket: knittingBasket,
};

function armchair({ clay }) {
  const green = 0x2f7d5b;
  const light = 0x3c9a71;
  clay.block([0, 0.3, 0], [1.5, 0.42, 1.25], 0.16, green);
  clay.block([0, 1.1, -0.55], [1.5, 1.75, 0.38], 0.18, green, { rot: [-0.12, 0, 0] });
  clay.block([0, 1.15, -0.4], [1.1, 1.35, 0.26], 0.12, light, { rot: [-0.12, 0, 0] });
  clay.block([0, 0.5, 0.05], [1.08, 0.24, 1.1], 0.11, light);
  for (const side of [1, -1]) {
    clay.block([side * 0.72, 0.62, 0.02], [0.32, 0.72, 1.25], 0.15, green);
    clay.ball([side * 0.72, 0.99, 0.05], [0.2, 0.13, 0.62], light);
    clay.ball([side * 0.6, 0.06, 0.5], [0.09, 0.09, 0.09], DARK_WOOD);
    clay.ball([side * 0.62, 1.93, -0.66], [0.2, 0.18, 0.18], green);
  }
  for (const [x, y] of [[-0.25, 1.45], [0.25, 1.45], [0, 1.15]]) {
    clay.ball([x, y, -0.27 - (y - 1.1) * 0.12], 0.035, GOLD);
  }
}

function chairSeat(clay, colour) {
  clay.block([0, 0.48, 0], [0.62, 0.09, 0.58], 0.04, colour);
  clay.ball([0, 0.54, 0.01], [0.27, 0.06, 0.25], RED);
  for (const x of [-0.24, 0.24]) {
    clay.worm([[x, 0.48, -0.24], [x, 1.3, -0.34]], [0.045, 0.04], colour);
    clay.worm([[x, 0.05, 0.22], [x, 0.46, 0.2]], [0.04], colour);
    clay.worm([[x, 0.05, -0.24], [x, 0.46, -0.22]], [0.04], colour);
  }
  for (const y of [0.78, 1.0, 1.22]) {
    clay.worm([[-0.24, y, -0.29 - (y - 0.7) * 0.08], [0, y + 0.03, -0.31 - (y - 0.7) * 0.08], [0.24, y, -0.29 - (y - 0.7) * 0.08]], [0.04], colour);
  }
}

function rockingChair({ clay }) {
  chairSeat(clay, WOOD);
  for (const x of [-0.24, 0.24]) {
    clay.worm([[x, 0.17, -0.55], [x, 0.04, 0], [x, 0.15, 0.5]], [0.04], DARK_WOOD);
    clay.worm([[x, 0.75, -0.28], [x * 1.15, 0.78, 0.2]], [0.04], WOOD);
  }
  clay.block([0, 0.86, -0.24], [0.5, 0.5, 0.07], 0.03, 0xd98ac0, { rot: [-0.1, 0, 0.05] });
}

function tippedChair({ clay }) {
  clay.block([0, 0.33, 0], [0.09, 0.6, 0.58], 0.04, WOOD);
  clay.ball([-0.06, 0.33, 0], [0.06, 0.26, 0.25], RED);
  for (const y of [0.08, 0.58]) {
    clay.worm([[0, y, -0.24], [-0.82, y * 0.92 + 0.02, -0.34]], [0.045, 0.04], WOOD);
    clay.worm([[0.02, y, 0.22], [0.42, y, 0.24]], [0.04], WOOD);
    clay.worm([[0.02, y, -0.22], [0.42, y, -0.24]], [0.04], WOOD);
  }
  for (const x of [-0.32, -0.54, -0.76]) {
    clay.worm([[x, 0.08, -0.29 + x * 0.05], [x, 0.56, -0.29 + x * 0.05]], [0.04], WOOD);
  }
}

function fireplace({ clay, glow }) {
  const bricks = [0xb5523c, 0xa4452f, 0xc0614a];
  for (let row = 0; row < 6; row++) {
    for (const side of [1, -1]) {
      clay.block([side * (0.78 + (row % 2) * 0.03), 0.14 + row * 0.23, 0.05], [0.44, 0.22, 0.62], 0.06, bricks[(row + (side > 0 ? 1 : 0)) % 3]);
    }
  }
  for (let brick = 0; brick < 5; brick++) {
    clay.block([-0.8 + brick * 0.4, 1.5, 0.05], [0.39, 0.24, 0.62], 0.06, bricks[brick % 3]);
  }
  clay.block([0, 0.75, -0.16], [1.3, 1.5, 0.14], 0.04, 0x3a2a30);
  clay.block([0, 1.7, 0.1], [2.25, 0.15, 0.8], 0.06, DARK_WOOD);
  clay.block([0, 0.04, 0.45], [2.1, 0.1, 0.7], 0.04, STONE);
  for (const [x, turn] of [[-0.12, 0.25], [0.14, -0.3]]) {
    clay.worm([[x - 0.32, 0.17, 0.1 + turn * 0.2], [x + 0.32, 0.17, 0.1 - turn * 0.2]], [0.085], DARK_WOOD);
  }
  for (const [x, height, colour] of [[-0.2, 0.42, 0xff8a3c], [0.02, 0.62, 0xffa63c], [0.22, 0.38, 0xff8a3c], [0.02, 0.34, 0xffe07a]]) {
    glow.turned([[0, 0], [0.13, 0.04], [0.14, height * 0.3], [0.06, height * 0.7], [0, height]], colour, { at: [x, 0.2, colour === 0xffe07a ? 0.17 : 0.08] });
  }
  [[-0.72, RED], [-0.25, PINE], [0.25, RED], [0.72, PINE]].forEach(([x, colour]) => stocking(clay, x, colour));
  for (let sprig = 0; sprig < 9; sprig++) {
    clay.ball([-0.8 + sprig * 0.2, 1.82, 0.2 + Math.sin(sprig * 2) * 0.05], [0.15, 0.09, 0.1], sprig % 2 ? PINE : 0x34875a);
    if (sprig % 2) clay.ball([-0.8 + sprig * 0.2, 1.89, 0.29], 0.035, RED);
  }
  for (const x of [-0.98, 0.98]) {
    clay.worm([[x, 1.78, 0.15], [x, 2.05, 0.15]], [0.05], CREAM);
    glow.ball([x, 2.13, 0.15], [0.035, 0.07, 0.035], LAMPLIGHT);
  }
}

function stocking(clay, x, colour) {
  clay.worm([[x, 1.55, 0.44], [x, 1.25, 0.46], [x + 0.03, 1.14, 0.48], [x + 0.14, 1.1, 0.5]], [0.085, 0.085, 0.09, 0.075], colour);
  clay.ring([x, 1.55, 0.44], 0.07, 0.042, CREAM, { rot: [Math.PI / 2, 0, 0] });
}

function christmasTree({ clay, glow }) {
  clay.turned([[0, 0], [0.26, 0], [0.33, 0.34], [0.29, 0.34], [0, 0.3]], RED);
  clay.worm([[0, 0.2, 0], [0, 0.65, 0]], [0.1], DARK_WOOD);
  [[0.88, 0.5, 0.95], [0.72, 1.05, 0.85], [0.53, 1.55, 0.75], [0.34, 2.0, 0.62]].forEach(([radius, base, height], tier) => {
    clay.turned([[0, 0.02], [radius * 0.8, -0.03], [radius, 0.05], [radius * 0.72, height * 0.35], [radius * 0.32, height * 0.75], [0, height]], tier % 2 ? 0x276b45 : PINE, { at: [0, base, 0], lump: 0.03 });
    const baubles = 7 - tier;
    for (let index = 0; index < baubles; index++) {
      const angle = (index / baubles) * Math.PI * 2 + tier * 0.7;
      const at = [Math.cos(angle) * radius * 0.93, base + 0.12, Math.sin(angle) * radius * 0.93];
      if (index % 2) glow.ball(at, 0.055, BULBS[(index + tier) % 4]);
      else clay.ball(at, 0.085, [GOLD, RED, 0x3b86c8][(index + tier) % 3]);
    }
  });
  for (let point = 0; point < 5; point++) {
    const angle = (point / 5) * Math.PI * 2 + Math.PI / 2;
    glow.worm([[0, 2.72, 0], [Math.cos(angle) * 0.18, 2.72 + Math.sin(angle) * 0.18, 0]], [0.08, 0.02], LAMPLIGHT);
  }
}

function workbench({ clay }) {
  clay.block([0, 0.78, 0], [1.9, 0.13, 0.85], 0.05, PALE_WOOD);
  for (const x of [-0.8, 0.8]) {
    for (const z of [-0.3, 0.3]) clay.worm([[x, 0, z], [x, 0.75, z]], [0.075], WOOD);
  }
  clay.block([0, 0.3, 0], [1.6, 0.08, 0.65], 0.03, WOOD);
  clay.worm([[-0.75, 0.88, 0.12], [-0.42, 0.88, 0.2]], [0.035], DARK_WOOD);
  clay.block([-0.4, 0.91, 0.2], [0.12, 0.12, 0.26], 0.035, STONE, { rot: [0, 0.25, 0] });
  clay.block([0.1, 1.02, -0.05], [0.42, 0.32, 0.3], 0.07, 0x3b86c8);
  clay.block([0.05, 1.28, -0.05], [0.24, 0.22, 0.24], 0.05, 0x3b86c8);
  for (const x of [-0.05, 0.25]) clay.ring([x, 0.92, 0.12], 0.07, 0.035, RED);
  for (const [x, z, colour] of [[0.55, 0.15, RED], [0.72, -0.05, GOLD], [0.58, -0.2, PINE]]) {
    clay.turned([[0, 0], [0.09, 0], [0.09, 0.17], [0, 0.18]], colour, { at: [x, 0.84, z] });
  }
  clay.block([-0.4, 0.44, 0.05], [0.5, 0.24, 0.42], 0.05, PINE);
}

function toyShelf({ clay }) {
  clay.block([0, 1.1, -0.02], [1.5, 2.2, 0.12], 0.04, DARK_WOOD);
  for (const x of [-0.72, 0.72]) clay.block([x, 1.1, 0.18], [0.1, 2.2, 0.5], 0.035, WOOD);
  for (const y of [0.1, 0.75, 1.4, 2.15]) clay.block([0, y, 0.18], [1.5, 0.09, 0.5], 0.03, WOOD);
  teddy(clay, [-0.42, 0.8, 0.22]);
  for (const [x, y, size, colour] of [[0.05, 0.92, 0.13, RED], [0.38, 0.95, 0.16, 0x3b86c8]]) {
    clay.ball([x, y, 0.24], size, colour);
    clay.ring([x, y, 0.24], size, size * 0.17, CREAM, { rot: [Math.PI / 2, 0.3, 0] });
  }
  [RED, GOLD, PINE].forEach((colour, index) => clay.block([-0.42 + (index % 2) * 0.24, 1.54 + Math.floor(index / 2) * 0.21, 0.24], [0.2, 0.2, 0.2], 0.04, colour, { rot: [0, index * 0.3, 0] }));
  clay.turned([[0, 0], [0.16, 0], [0.16, 0.2], [0, 0.21]], RED, { at: [0.36, 1.45, 0.24] });
  clay.ring([0.36, 1.66, 0.24], 0.155, 0.025, GOLD, { rot: [Math.PI / 2, 0, 0] });
  clay.block([0, 0.3, 0.24], [0.9, 0.3, 0.34], 0.06, TEAL);
}

function teddy(clay, [x, y, z]) {
  const fur = 0xc98d4e;
  clay.ball([x, y + 0.13, z], [0.13, 0.14, 0.11], fur);
  clay.ball([x, y + 0.34, z], [0.11, 0.1, 0.1], fur);
  for (const side of [1, -1]) {
    clay.ball([x + side * 0.09, y + 0.43, z], 0.04, fur);
    clay.ball([x + side * 0.11, y + 0.04, z + 0.09], [0.05, 0.045, 0.07], fur);
    clay.ball([x + side * 0.035, y + 0.36, z + 0.095], 0.014, 0x2b1712);
  }
  clay.ball([x, y + 0.32, z + 0.1], [0.04, 0.03, 0.02], CREAM);
}

function rug({ clay }) {
  [[1.55, RED], [1.25, CREAM], [0.95, PINE], [0.55, CREAM], [0.3, RED]].forEach(([radius, colour], ring) =>
    clay.ball([0, 0.012 + ring * 0.008, 0], [radius, 0.026, radius * 0.72], colour, { lump: 0 }));
}

function doormat({ clay }) {
  clay.block([0, 0.03, 0], [1.3, 0.06, 0.6], 0.03, 0x8f6b3f);
  clay.block([0, 0.055, 0], [1.05, 0.03, 0.38], 0.015, 0xb58c56);
  for (const x of [-0.25, 0, 0.25]) clay.ball([x, 0.07, 0], [0.07, 0.015, 0.07], RED);
}

function cookie(clay, x, y, z, bitten) {
  clay.ball([x, y, z], [0.12, 0.035, 0.12], 0xd89a54);
  for (const [across, along] of [[0.04, 0.03], [-0.05, 0.02], [0, -0.05]]) clay.ball([x + across, y + 0.03, z + along], 0.018, 0x4a2415);
  if (bitten) clay.ball([x + 0.1, y + 0.01, z + 0.05], [0.055, 0.04, 0.055], CREAM);
}

/** What is left of the plateful. */
function cookiePlate({ clay }) {
  clay.turned([[0, 0], [0.2, 0], [0.36, 0.05], [0.37, 0.07], [0.2, 0.04], [0, 0.035]], CREAM);
  clay.ring([0, 0.062, 0], 0.35, 0.013, RED, { rot: [Math.PI / 2, 0, 0], lump: 0 });
  cookie(clay, 0.05, 0.08, 0.02, true);
}

function crumbs({ clay }, random) {
  for (let crumb = 0; crumb < 26; crumb++) {
    const angle = random() * Math.PI * 2;
    const reach = Math.sqrt(random()) * 0.45;
    const size = 0.014 + random() * 0.026;
    clay.ball([Math.cos(angle) * reach, size * 0.7, Math.sin(angle) * reach * 0.7], [size, size * 0.8, size], crumb % 3 ? 0xd98f45 : 0x9b4a22);
  }
}

function teaTable({ clay }, random) {
  clay.turned([[0, 0], [0.34, 0], [0.12, 0.1], [0.09, 0.68], [0, 0.7]], DARK_WOOD);
  clay.turned([[0, 0], [0.78, 0], [0.8, 0.05], [0.78, 0.09], [0, 0.09]], PALE_WOOD, { at: [0, 0.68, 0] });
  clay.turned([[0, 0], [0.56, 0], [0.57, 0.015], [0, 0.02]], 0x5d9c94, { at: [0, 0.77, 0] });
  clay.fluff([0, 0.785, 0], 0.55, 0.035, 26, 0xdff0ea);
  clay.ball([-0.32, 0.96, -0.14], [0.19, 0.17, 0.19], 0x5aa0d0);
  clay.worm([[-0.16, 0.93, -0.1], [-0.05, 0.98, -0.07], [0.0, 1.08, -0.05]], [0.045, 0.035, 0.028], 0x5aa0d0);
  clay.ring([-0.52, 0.97, -0.2], 0.085, 0.025, 0x5aa0d0, { rot: [0, 0.4, 0] });
  clay.ball([-0.32, 1.14, -0.14], [0.07, 0.04, 0.07], CREAM);
  clay.ball([-0.32, 1.19, -0.14], 0.028, RED);
  clay.turned([[0, 0], [0.13, 0.01], [0.16, 0.03], [0, 0.025]], CREAM, { at: [0.36, 0.79, -0.22] });
  clay.turned([[0, 0], [0.05, 0], [0.09, 0.1], [0.075, 0.1], [0, 0.07]], 0x5aa0d0, { at: [0.36, 0.81, -0.22] });
  for (let scrap = 0; scrap < 6; scrap++) {
    clay.block([-0.2 + (scrap % 3) * 0.24 + random() * 0.05, 0.805, 0.16 + Math.floor(scrap / 3) * 0.2], [0.2, 0.02, 0.15], 0.006, 0xfffdf2, { rot: [0, random() * 2.4, 0], lump: 0 });
  }
}

function dresser({ clay }) {
  clay.block([0, 0.45, 0], [1.7, 0.9, 0.62], 0.07, 0x5f8f7e);
  clay.block([0, 0.93, 0.02], [1.82, 0.1, 0.72], 0.04, PALE_WOOD);
  for (const x of [-0.42, 0.42]) {
    clay.block([x, 0.45, 0.31], [0.72, 0.7, 0.06], 0.03, 0x74a895);
    clay.ball([x * 0.35, 0.5, 0.37], 0.04, GOLD);
  }
  clay.block([0, 1.75, -0.22], [1.7, 1.6, 0.1], 0.04, 0x4f7a6b);
  for (const x of [-0.82, 0.82]) clay.block([x, 1.75, -0.05], [0.09, 1.6, 0.4], 0.03, 0x5f8f7e);
  for (const y of [1.65, 2.2]) clay.block([0, y, -0.05], [1.66, 0.07, 0.4], 0.025, PALE_WOOD);
  for (const [x, colour] of [[-0.55, 0x5aa0d0], [-0.18, CREAM], [0.2, 0xd98ac0], [0.56, CREAM]]) {
    clay.ball([x, 1.87, -0.08], [0.16, 0.16, 0.03], colour, { rot: [-0.15, 0, 0] });
    clay.ball([x, 1.87, -0.045], [0.1, 0.1, 0.02], colour === CREAM ? RED : CREAM, { rot: [-0.15, 0, 0] });
  }
  [RED, GOLD, PINE, 0xd98ac0].forEach((colour, index) => {
    clay.turned([[0, 0], [0.09, 0], [0.1, 0.14], [0.07, 0.19], [0, 0.2]], colour, { at: [-0.55 + index * 0.3, 2.24, -0.05] });
    clay.ball([-0.55 + index * 0.3, 2.45, -0.05], [0.08, 0.035, 0.08], CREAM);
  });
  recipeBook(clay);
}

/** Lying open on a stand, with the jagged stub of a missing page. */
function recipeBook(clay) {
  clay.block([0.05, 1.1, 0.12], [0.78, 0.05, 0.5], 0.02, RED, { rot: [0.5, 0, 0] });
  for (const side of [1, -1]) {
    clay.block([0.05 + side * 0.18, 1.15, 0.13], [0.34, 0.05, 0.44], 0.02, 0xfffdf2, { rot: [0.5, 0, side * -0.06], lump: 0 });
    for (let line = 0; line < 4; line++) {
      clay.worm([[0.05 + side * 0.18 - 0.11, 1.265 - line * 0.045, 0.03 + line * 0.082], [0.05 + side * 0.18 + 0.1, 1.265 - line * 0.045, 0.03 + line * 0.082]], [0.008], 0x9b8a78, { lump: 0 });
    }
  }
  for (let tooth = 0; tooth < 6; tooth++) {
    clay.ball([0.08, 1.29 - tooth * 0.035, -0.03 + tooth * 0.065], [0.035, 0.03, 0.022], 0xf1e3c0, { lump: 0 });
  }
  clay.worm([[0.36, 1.2, 0.3], [0.38, 1.05, 0.42]], [0.022, 0.014], 0xd98ac0);
}

function windowPane(clay, glow, width, height, y) {
  clay.block([0, y, 0.03], [width + 0.26, height + 0.26, 0.12], 0.05, WOOD);
  glow.block([0, y, 0.08], [width, height, 0.05], 0.02, NIGHT, { lump: 0 });
  clay.block([0, y, 0.12], [0.06, height, 0.05], 0.02, WOOD);
  clay.block([0, y, 0.12], [width, 0.06, 0.05], 0.02, WOOD);
  clay.block([0, y - height / 2 - 0.13, 0.17], [width + 0.4, 0.1, 0.32], 0.04, PALE_WOOD);
}

function glitterWindow({ clay, glow }, random) {
  windowPane(clay, glow, 1.05, 1.05, 1.65);
  for (let fleck = 0; fleck < 44; fleck++) {
    const size = 0.012 + random() * 0.02;
    glow.ball([(random() - 0.5) * 1.15, 1.03 + random() ** 1.6 * 1.0, 0.13 + random() * 0.02], size, [0xffc6f2, 0xfff0a8, 0xc9b0ff][fleck % 3], { lump: 0 });
  }
  for (const side of [1, -1]) {
    clay.worm([[side * 0.72, 2.32, 0.12], [side * 0.66, 1.75, 0.16], [side * 0.8, 1.1, 0.12]], [0.13, 0.1, 0.13], RED);
  }
  clay.worm([[-0.92, 2.36, 0.14], [0.92, 2.36, 0.14]], [0.04], GOLD);
}

function emptyFrame({ clay }) {
  clay.block([0, 1.75, 0.04], [0.92, 1.06, 0.07], 0.03, GOLD);
  clay.block([0, 1.8, 0.08], [0.68, 0.74, 0.04], 0.015, 0xf3e7cf);
  for (const x of [-0.42, 0.42]) {
    for (const y of [1.26, 2.24]) clay.ball([x, y, 0.08], 0.085, GOLD);
  }
  clay.block([0, 1.33, 0.1], [0.56, 0.12, 0.04], 0.018, 0xc98f1c);
  clay.worm([[-0.2, 1.33, 0.125], [0.2, 1.33, 0.125]], [0.012], DARK_WOOD, { lump: 0 });
  clay.worm([[-0.3, 2.28, 0.03], [0, 2.5, 0.03], [0.3, 2.28, 0.03]], [0.015], DARK_WOOD, { lump: 0 });
}

function knittingBasket({ clay }) {
  clay.turned([[0, 0], [0.26, 0], [0.34, 0.26], [0.3, 0.27], [0, 0.2]], PALE_WOOD);
  clay.ring([0, 0.27, 0], 0.325, 0.035, WOOD, { rot: [Math.PI / 2, 0, 0] });
  for (const [x, y, z, colour] of [[-0.12, 0.33, 0.03, RED], [0.13, 0.33, 0.06, 0x3b86c8], [0.02, 0.36, -0.12, GOLD]]) {
    clay.ball([x, y, z], 0.14, colour);
    clay.ring([x, y, z], 0.135, 0.016, colour, { rot: [0.6, 0.5, 0] });
  }
  clay.worm([[-0.05, 0.4, 0], [0.26, 0.78, 0.08]], [0.016], CREAM);
  clay.worm([[0.08, 0.4, 0], [-0.2, 0.76, 0.1]], [0.016], CREAM);
}

function toyMachine({ clay, glow }) {
  clay.block([0, 0.72, 0], [1.5, 1.15, 0.95], 0.12, RED);
  clay.block([0, 0.12, 0], [1.66, 0.22, 1.1], 0.07, WOOD);
  clay.block([0, 1.34, 0], [1.62, 0.13, 1.06], 0.05, CREAM);
  clay.turned([[0, 0], [0.13, 0], [0.15, 0.22], [0.42, 0.52], [0.46, 0.6], [0.38, 0.56], [0, 0.3]], GOLD, { at: [-0.32, 1.36, 0] });
  clay.worm([[0.45, 1.36, 0], [0.45, 1.75, 0], [0.62, 1.95, 0], [0.82, 1.9, 0.05]], [0.085, 0.085, 0.085, 0.1], TEAL);
  clay.block([0.42, 0.42, 0.62], [0.5, 0.09, 0.5], 0.035, TEAL, { rot: [0.45, 0, 0] });
  clay.block([0.42, 0.62, 0.47], [0.46, 0.34, 0.05], 0.02, 0x33283a);
  cog(clay, [-0.36, 0.86, 0.5], 0.28, GOLD);
  cog(clay, [-0.02, 0.6, 0.5], 0.17, TEAL);
  cog(clay, [-0.52, 0.42, 0.5], 0.17, CREAM);
  [-0.55, -0.18, 0.18, 0.55].forEach((x, index) => glow.ball([x, 1.34, 0.55], 0.052, BULBS[index]));
  glow.ball([0.45, 1.05, 0.485], [0.17, 0.12, 0.03], LAMPLIGHT);
  clay.ring([0.45, 1.05, 0.485], 0.16, 0.03, CREAM, { scale: [1.1, 0.8, 1] });
  clay.worm([[0.76, 0.75, 0], [0.98, 0.8, 0], [1.02, 1.08, 0.02]], [0.04, 0.035, 0.035], DARK_WOOD);
  clay.ball([1.02, 1.14, 0.02], 0.08, GOLD);
}

function cog(clay, [x, y, z], radius, colour) {
  const teeth = Math.round(radius * 34);
  clay.ring([x, y, z], radius * 0.72, radius * 0.24, colour, { scale: [1, 1, 0.7] });
  clay.ball([x, y, z], [radius * 0.32, radius * 0.32, 0.05], colour);
  for (let tooth = 0; tooth < teeth; tooth++) {
    const angle = (tooth / teeth) * Math.PI * 2;
    clay.ball([x + Math.cos(angle) * radius, y + Math.sin(angle) * radius, z], [0.045, 0.045, 0.04], colour);
  }
  for (const angle of [0, Math.PI / 3, (Math.PI * 2) / 3]) {
    const [across, up] = [Math.cos(angle) * radius * 0.7, Math.sin(angle) * radius * 0.7];
    clay.worm([[x - across, y - up, z], [x + across, y + up, z]], [radius * 0.11], colour);
  }
}
