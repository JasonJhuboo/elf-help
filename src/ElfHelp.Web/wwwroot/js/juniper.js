// The reindeer: Juniper, young and nervous, and Thistle, the big worried head of the herd. Front legs stand in for arms, so the usual walk becomes a trot.
import { addFace, onBall } from './faces.js';
import { Puppet } from './puppet.js';

const COAT = 0xa87446;
const CREAM = 0xf0d9b4;
const DARK = 0x6a4128;
const ANTLER = 0xd9b487;
const TEAL = 0x2d8c86;
const PLUM = 0x8a3f78;
const GOLD = 0xf2b632;
const GROWN_UP = 1.3;

export const createJuniper = (palette, detail) => createReindeer(palette, detail, TEAL);

export function createThistle(palette, detail) {
  const thistle = createReindeer(palette, detail, PLUM);
  thistle.root.scale.setScalar(GROWN_UP);
  return thistle;
}

function createReindeer(palette, detail, scarf) {
  const juniper = new Puppet(palette, detail, { stride: 0.55, bounce: 0.06, armSwing: 0.55, lean: 0, stepsPerUnit: 3.4 });
  for (const [name, x, z] of [['armLeft', 0.17, 0.3], ['armRight', -0.17, 0.3], ['legLeft', 0.18, -0.34], ['legRight', -0.18, -0.34]]) {
    juniper.part(name, [x, 0.66, z], clay => {
      clay.worm([[0, 0, 0], [0, -0.28, 0.01], [0, -0.52, 0]], [0.12, 0.07, 0.06], COAT);
      clay.turned([[0, 0], [0.09, 0], [0.085, 0.07], [0.062, 0.12], [0, 0.13]], DARK, { at: [0, -0.655, 0.01] });
      clay.fluff([0, -0.51, 0], 0.05, 0.034, 8, CREAM);
    });
  }
  juniper.part('body', [0, 0.82, 0], clay => {
    clay.ball([0, 0, -0.03], [0.32, 0.3, 0.5], COAT);
    clay.ball([0, -0.07, -0.02], [0.27, 0.25, 0.44], CREAM);
    clay.worm([[0, 0.08, 0.3], [0, 0.3, 0.46], [0, 0.46, 0.5]], [0.2, 0.165, 0.15], COAT);
    clay.ball([0, 0.13, 0.46], [0.15, 0.17, 0.13], CREAM, { lump: 0.025 });
    clay.ball([0, 0.14, -0.52], [0.075, 0.11, 0.07], CREAM, { rot: [-0.5, 0, 0] });
    clay.ring([0, 0.3, 0.45], 0.175, 0.04, scarf, { rot: [Math.PI / 2 - 0.45, 0, 0] });
    clay.ball([0, 0.17, 0.62], 0.055, GOLD);
    clay.ball([0, 0.01, -0.06], [0.33, 0.302, 0.17], scarf);
    for (const side of [1, -1]) {
      clay.ball([side * 0.25, 0.17, 0.02], 0.028, GOLD);
      clay.ball([side * 0.12, 0.26, -0.33], [0.035, 0.02, 0.035], CREAM);
      clay.ball([side * 0.2, 0.2, -0.38], [0.03, 0.02, 0.03], CREAM);
    }
  });
  juniper.part('head', [0, 1.3, 0.5], clay => {
    clay.ball([0, 0.14, 0.02], [0.23, 0.22, 0.23], COAT);
    clay.ball([0, 0.06, 0.23], [0.15, 0.125, 0.17], CREAM);
    for (const side of [1, -1]) {
      clay.worm([[side * 0.18, 0.2, -0.05], [side * 0.3, 0.23, -0.07], [side * 0.4, 0.17, -0.07]], [0.06, 0.07, 0.018], COAT);
      clay.ball([side * 0.3, 0.215, -0.02], [0.065, 0.032, 0.02], CREAM, { rot: [0, 0, -side * 0.2] });
      clay.worm([[side * 0.09, 0.32, -0.03], [side * 0.17, 0.5, -0.07], [side * 0.29, 0.64, -0.05], [side * 0.28, 0.8, -0.02]], [0.036, 0.034, 0.03, 0.02], ANTLER);
      clay.worm([[side * 0.17, 0.5, -0.07], [side * 0.13, 0.64, -0.03]], [0.028, 0.018], ANTLER);
      clay.worm([[side * 0.28, 0.63, -0.05], [side * 0.41, 0.69, -0.03]], [0.026, 0.017], ANTLER);
      clay.ball([side * 0.17, 0.08, 0.17], [0.045, 0.034, 0.03], 0xd98a66);
    }
    for (const [x, y] of [[-0.06, 0.34], [0.03, 0.36], [0.09, 0.33]]) {
      clay.ball([x, y, 0.06], [0.055, 0.05, 0.06], CREAM);
    }
  });
  addFace(juniper, {
    eyes: { x: 0.118, y: 0.185, z: 0.21, size: 0.042, turn: 0.4 },
    brows: { y: 0.285, z: 0.185, width: 0.042, colour: DARK },
    mouth: { at: [0, -0.002, 0], width: 0.065, surface: onBall([0, 0.06, 0.23], [0.15, 0.125, 0.17]) },
    gloss: clay => clay.ball([0, 0.12, 0.385], [0.062, 0.048, 0.04], 0x3a2220, { lump: 0 }),
  });
  return juniper;
}
