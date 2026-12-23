// Waddles the penguin and Professor Hoot the owl: one round body, flippers or wings, and big feet.
import { addFace, onBall } from './faces.js';
import { addCheeks } from './figures.js';
import { Puppet } from './puppet.js';

const NAVY = 0x33456e;
const WHITE = 0xfbf7ee;
const ORANGE = 0xf08a2c;
const YELLOW = 0xf4c23a;

export function createWaddles(palette, detail) {
  const waddles = new Puppet(palette, detail, { stride: 0.5, bounce: 0.05, armSwing: 0.35, lean: 0.05, stepsPerUnit: 6 });
  waddles.waddle = 0.16;
  feet(waddles, 0.13, 0.13, ORANGE);
  waddles.part('body', [0, 0.4, 0], clay => {
    clay.ball([0, 0, 0], [0.31, 0.36, 0.28], NAVY);
    clay.ball([0, -0.03, 0.075], [0.25, 0.3, 0.23], WHITE);
    clay.ball([0, -0.25, -0.25], [0.09, 0.05, 0.12], NAVY);
    clay.ring([0, 0.27, 0.01], 0.215, 0.058, YELLOW, { rot: [Math.PI / 2 - 0.08, 0, 0] });
    clay.worm([[0.1, 0.25, 0.2], [0.15, 0.12, 0.29], [0.15, 0.0, 0.31]], [0.05, 0.058, 0.062], YELLOW);
    clay.worm([[0.09, 0.03, 0.352], [0.21, 0.03, 0.33]], [0.018], ORANGE);
  });
  flippers(waddles, [0.27, 0.6], NAVY, [0.055, 0.21, 0.11]);
  waddles.part('head', [0, 0.68, 0.01], clay => {
    const front = onBall([0, 0.18, 0.045], [0.215, 0.19, 0.2]);
    clay.ball([0, 0.18, 0], [0.265, 0.24, 0.24], NAVY);
    clay.ball([0.09, 0.19, 0.06], [0.14, 0.15, 0.19], WHITE);
    clay.ball([-0.09, 0.19, 0.06], [0.14, 0.15, 0.19], WHITE);
    clay.ball([0, 0.11, 0.06], [0.18, 0.11, 0.18], WHITE);
    clay.turned([[0, 0.0], [0.068, 0.0], [0.05, 0.06], [0.02, 0.115], [0, 0.125]], ORANGE, { at: [0, 0.165, 0.215], rot: [Math.PI / 2 + 0.12, 0, 0], scale: [1.15, 1, 0.75] });
    addCheeks(clay, 0.155, 0.12, front, 0.04, 0xf0a08c);
    for (const side of [1, -1]) {
      clay.ball([side * 0.265, 0.2, 0], [0.06, 0.09, 0.09], 0xd8434a, { lump: 0.015 });
    }
    clay.worm([[-0.265, 0.24, 0], [-0.18, 0.4, 0], [0, 0.45, 0], [0.18, 0.4, 0], [0.265, 0.24, 0]], [0.022], 0xd8434a);
  });
  addFace(waddles, {
    eyes: { x: 0.092, y: 0.225, z: 0.225, size: 0.036, turn: 0.25 },
    brows: { y: 0.315, z: 0.205, width: 0.036, colour: NAVY },
    mouth: { at: [0, 0.075, 0], width: 0.045, surface: () => 0.238 },
  });
  return waddles;
}

export function createHoot(palette, detail) {
  const brown = 0x94694a;
  const cream = 0xf0dcb8;
  const hoot = new Puppet(palette, detail, { stride: 0.4, bounce: 0.06, armSwing: 0.4, lean: 0.03, stepsPerUnit: 6 });
  feet(hoot, 0.11, 0.1, YELLOW);
  hoot.part('body', [0, 0.38, 0], clay => {
    clay.ball([0, 0, 0], [0.3, 0.34, 0.26], brown);
    clay.ball([0, -0.03, 0.08], [0.22, 0.27, 0.2], cream);
    const front = onBall([0, -0.03, 0.08], [0.22, 0.27, 0.2]);
    for (let row = 0; row < 3; row++) {
      for (let feather = -1; feather <= 1; feather++) {
        const x = (feather + (row % 2) * 0.5 - 0.25) * 0.1;
        clay.worm([[x - 0.03, 0.06 - row * 0.1, front(x - 0.03, 0.06 - row * 0.1)], [x, 0.035 - row * 0.1, front(x, 0.035 - row * 0.1)], [x + 0.03, 0.06 - row * 0.1, front(x + 0.03, 0.06 - row * 0.1)]], [0.008, 0.013, 0.008], 0xb98552, { lump: 0 });
      }
    }
    clay.ball([0.06, 0.24, 0.23], [0.06, 0.042, 0.03], 0x3d7fb8, { rot: [0, 0, 0.35] });
    clay.ball([-0.06, 0.24, 0.23], [0.06, 0.042, 0.03], 0x3d7fb8, { rot: [0, 0, -0.35] });
    clay.ball([0, 0.24, 0.25], 0.026, 0x2f6fa6);
  });
  flippers(hoot, [0.27, 0.56], 0x7b553a, [0.06, 0.22, 0.14]);
  hoot.part('head', [0, 0.64, 0], clay => {
    clay.ball([0, 0.17, 0], [0.29, 0.23, 0.24], brown);
    for (const side of [1, -1]) {
      clay.ball([side * 0.108, 0.19, 0.17], [0.12, 0.12, 0.07], cream);
      clay.worm([[side * 0.17, 0.33, 0.03], [side * 0.25, 0.46, 0.0]], [0.06, 0.012], brown);
      clay.ring([side * 0.108, 0.19, 0.236], 0.085, 0.011, YELLOW, { lump: 0 });
    }
    clay.turned([[0, 0], [0.036, 0], [0.028, 0.04], [0, 0.085]], ORANGE, { at: [0, 0.155, 0.225], rot: [2.4, 0, 0] });
    clay.block([0, 0.41, 0], [0.4, 0.035, 0.4], 0.015, 0x3a3f58, { rot: [0, 0.5, 0.06] });
    clay.turned([[0, 0], [0.16, 0], [0.15, 0.07], [0, 0.08]], 0x3a3f58, { at: [0, 0.34, 0] });
    clay.worm([[0, 0.435, 0], [0.16, 0.44, 0.1], [0.19, 0.33, 0.13]], [0.012], YELLOW, { lump: 0 });
    clay.ball([0.19, 0.31, 0.13], [0.025, 0.045, 0.025], YELLOW);
  });
  addFace(hoot, {
    eyes: { x: 0.108, y: 0.19, z: 0.232, size: 0.046, turn: 0.12 },
    brows: { y: 0.315, z: 0.2, width: 0.06, colour: 0x6c4a32 },
    mouth: { at: [0, 0.055, 0], width: 0.045, surface: () => 0.215 },
  });
  return hoot;
}

function feet(bird, across, size, colour) {
  for (const [name, side] of [['legLeft', 1], ['legRight', -1]]) {
    bird.part(name, [side * across, 0.12, 0.02], clay => {
      for (const toe of [-1, 0, 1]) {
        clay.worm([[0, -0.07, 0], [toe * size * 0.45, -0.085, size * 1.15]], [size * 0.36, size * 0.27], colour);
      }
    });
  }
}

function flippers(bird, [across, height], colour, size) {
  for (const [name, side] of [['armLeft', 1], ['armRight', -1]]) {
    bird.part(name, [side * across, height, 0], clay => {
      clay.ball([side * 0.055, -size[1] * 0.82, 0], size, colour, { rot: [0, 0, side * 0.3] });
    });
  }
}
