// Santa and Mrs Claus.
import { addFace, onBall } from './faces.js';
import { addArms, addCheeks, addLegs } from './figures.js';
import { Puppet } from './puppet.js';

const SKIN = 0xf0b492;
const ROSY = 0xe27466;
const RED = 0xc5262c;
const DEEP_RED = 0xa01d25;
const WHITE = 0xfffaf0;
const BLACK = 0x33283a;
const GOLD = 0xf2b632;

export function createSanta(palette, detail) {
  const santa = new Puppet(palette, detail, { stride: 0.45, bounce: 0.04, armSwing: 0.4, lean: 0.03, stepsPerUnit: 3 });
  addLegs(santa, { hip: [0.2, 0.44], thick: 0.16, colour: RED, foot: BLACK, footSize: [0.165, 0.13, 0.25] });
  santa.part('body', [0, 0.9, 0], clay => {
    clay.ball([0, 0, 0], [0.6, 0.6, 0.54], RED);
    clay.ball([0, 0.36, -0.01], [0.42, 0.3, 0.37], RED);
    clay.fluff([0, -0.42, 0], 0.43, 0.095, 18, WHITE);
    clay.worm([[0, 0.5, 0.31], [0, 0.2, 0.52], [0, -0.05, 0.545], [0, -0.38, 0.44]], [0.075], WHITE, { lump: 0.02 });
    clay.ring([0, -0.08, 0], 0.595, 0.05, BLACK, { rot: [Math.PI / 2, 0, 0], scale: [1, 0.91, 1.5] });
    clay.block([0, -0.08, 0.58], [0.24, 0.2, 0.07], 0.035, GOLD);
    clay.block([0, -0.08, 0.61], [0.13, 0.1, 0.04], 0.018, BLACK);
  });
  addArms(santa, { shoulder: [0.42, 1.27], reach: 0.6, thick: 0.145, colour: RED, cuff: WHITE, hand: BLACK });
  santa.part('head', [0, 1.42, 0.03], clay => {
    const front = onBall([0, 0.27, 0], [0.36, 0.35, 0.34]);
    clay.ball([0, 0.27, 0], [0.36, 0.35, 0.34], SKIN);
    clay.ball([0, 0.26, 0.355], [0.075, 0.066, 0.065], 0xe79274);
    addCheeks(clay, 0.2, 0.235, front, 0.075, ROSY);
    beard(clay);
    for (const side of [1, -1]) {
      clay.ball([side * 0.33, 0.24, 0.02], [0.09, 0.15, 0.11], WHITE);
    }
  });
  addFace(santa, {
    eyes: { x: 0.12, y: 0.335, z: 0.31, size: 0.04, turn: 0.32 },
    brows: { y: 0.44, z: 0.3, width: 0.075, thick: 0.028, colour: WHITE },
    mouth: { at: [0, 0.1, 0], width: 0.075, surface: () => 0.405 },
  });
  santaHat(santa);
  return santa;
}

function beard(clay) {
  const curls = [[0, 0.0, 0.29, 0.17], [0.15, 0.05, 0.25, 0.14], [-0.15, 0.05, 0.25, 0.14], [0.26, 0.13, 0.15, 0.115], [-0.26, 0.13, 0.15, 0.115],
    [0.08, -0.13, 0.31, 0.13], [-0.09, -0.13, 0.31, 0.13], [0, -0.24, 0.33, 0.105], [0.17, -0.07, 0.26, 0.11], [-0.17, -0.07, 0.26, 0.11]];
  for (const [x, y, z, size] of curls) {
    clay.ball([x, y, z], [size, size, size * 0.75], WHITE, { lump: 0.02 });
  }
  for (const side of [1, -1]) {
    clay.worm([[side * 0.02, 0.195, 0.4], [side * 0.11, 0.17, 0.39], [side * 0.21, 0.19, 0.31]], [0.05, 0.058, 0.02], WHITE);
  }
}

function santaHat(santa) {
  santa.part('hat', [0, 0.5, -0.02], clay => {
    clay.turned([[0, 0], [0.33, 0], [0.32, 0.09], [0.25, 0.2], [0.17, 0.3], [0, 0.37]], RED);
    clay.fluff([0, 0.02, 0], 0.32, 0.082, 15, WHITE);
  }, { parent: 'head' });
  santa.parts.hat.rotation.x = -0.12;
  santa.part('tip', [0, 0.25, 0], clay => {
    clay.worm([[0, 0, 0], [0.05, 0.13, -0.02], [0.2, 0.17, -0.02], [0.34, 0.05, 0], [0.39, -0.1, 0.02]], [0.17, 0.13, 0.1, 0.07, 0.045], RED);
    clay.ball([0.4, -0.18, 0.02], 0.09, WHITE, { lump: 0.02 });
  }, { parent: 'hat' });
}

export function createMrsClaus(palette, detail) {
  const mrsClaus = new Puppet(palette, detail, { stride: 0.3, bounce: 0.04, armSwing: 0.45, lean: 0.03, stepsPerUnit: 3.6 });
  addLegs(mrsClaus, { hip: [0.13, 0.36], thick: 0.075, colour: WHITE, foot: BLACK, footSize: [0.1, 0.085, 0.15] });
  mrsClaus.part('body', [0, 0.26, 0], clay => {
    clay.turned([[0, 0], [0.46, 0.0], [0.485, 0.05], [0.43, 0.25], [0.31, 0.55], [0.29, 0.72], [0.24, 0.92], [0.1, 1.02], [0, 1.03]], RED);
    clay.fluff([0, 0.04, 0], 0.455, 0.07, 22, WHITE);
    clay.turned([[0.478, 0.13], [0.45, 0.25], [0.33, 0.55], [0.312, 0.64]], WHITE, { arc: 1.5, lump: 0.004 });
    clay.worm([-0.75, -0.4, 0, 0.4, 0.75].map(angle => [Math.sin(angle) * 0.485, 0.13, Math.cos(angle) * 0.485]), [0.03], WHITE);
    clay.ring([0, 0.6, 0], 0.292, 0.036, WHITE, { rot: [Math.PI / 2, 0, 0], scale: [1, 1, 1.4] });
    for (const x of [-0.1, 0, 0.1]) {
      clay.ball([x, 0.24 - Math.abs(x) * 0.2, 0.455 - Math.abs(x) * 0.12], 0.026, 0x3a9b5c);
    }
    clay.ring([0, 0.93, 0], 0.2, 0.09, 0x3a8a5c, { rot: [Math.PI / 2 - 0.1, 0, 0], scale: [1.1, 1, 1] });
    clay.ball([0, 0.86, 0.27], [0.06, 0.06, 0.035], GOLD);
  });
  addArms(mrsClaus, { shoulder: [0.24, 1.12], reach: 0.5, thick: 0.095, colour: RED, cuff: WHITE, hand: SKIN });
  mrsClaus.part('head', [0, 1.28, 0.01], clay => {
    const front = onBall([0, 0.26, 0], [0.31, 0.3, 0.29]);
    clay.ball([0, 0.26, 0], [0.31, 0.3, 0.29], SKIN);
    clay.ball([0, 0.225, 0.29], [0.04, 0.036, 0.036], 0xe79274);
    addCheeks(clay, 0.17, 0.18, front, 0.06, ROSY);
    clay.ball([0, 0.36, -0.07], [0.34, 0.27, 0.28], WHITE, { lump: 0.02 });
    for (const [x, y, size] of [[-0.2, 0.44, 0.1], [-0.08, 0.49, 0.105], [0.05, 0.49, 0.105], [0.18, 0.45, 0.1], [0.29, 0.31, 0.08], [-0.29, 0.31, 0.08]]) {
      clay.ball([x, y, 0.18 - Math.abs(x) * 0.45], [size, size * 0.8, size * 0.75], WHITE, { lump: 0.02 });
    }
    clay.ball([0, 0.68, -0.08], [0.17, 0.15, 0.16], WHITE, { lump: 0.02 });
    clay.ring([0, 0.575, -0.08], 0.13, 0.03, RED, { rot: [Math.PI / 2, 0, 0] });
    for (const side of [1, -1]) {
      clay.ball([side * 0.12, 0.66, 0.07], [0.05, 0.03, 0.02], 0x2c7a4b, { rot: [0, 0, side * 0.4] });
      clay.ring([side * 0.108, 0.268, 0.292], 0.075, 0.011, GOLD, { rot: [0, side * 0.25, 0], lump: 0 });
      clay.worm([[side * 0.18, 0.275, 0.27], [side * 0.27, 0.29, 0.13], [side * 0.31, 0.28, 0]], [0.009], GOLD, { lump: 0 });
    }
    clay.ball([0, 0.665, 0.085], 0.025, RED);
    clay.worm([[-0.035, 0.275, 0.3], [0, 0.285, 0.305], [0.035, 0.275, 0.3]], [0.01], GOLD, { lump: 0 });
  });
  addFace(mrsClaus, {
    eyes: { x: 0.108, y: 0.268, z: 0.262, size: 0.036, turn: 0.3 },
    brows: { y: 0.385, z: 0.262, width: 0.048, colour: 0xe8ddd0 },
    mouth: { at: [0, 0.13, 0], width: 0.075, surface: onBall([0, 0.26, 0], [0.31, 0.3, 0.29]) },
  });
  return mrsClaus;
}
