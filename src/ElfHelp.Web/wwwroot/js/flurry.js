// Flurry, the snow person who polishes the snow globes and melts a little when worried.
import { addFace, onBall } from './faces.js';
import { addArms, addCheeks, addLegs } from './figures.js';
import { Puppet } from './puppet.js';

const SNOW = 0xf2f8ff;
const SHADE = 0xd5e4f6;
const APRON = 0x5b8fd6;
const CREAM = 0xfff6e4;
const COAL = 0x2c2a33;
const CARROT = 0xee7f22;

export function createFlurry(palette, detail) {
  const flurry = new Puppet(palette, detail, { stride: 0.25, bounce: 0.06, armSwing: 0.4, lean: 0.05, stepsPerUnit: 3.4 });
  addLegs(flurry, { hip: [0.18, 0.2], thick: 0.12, colour: SHADE, foot: SHADE, footSize: [0.17, 0.09, 0.2] });
  flurry.part('body', [0, 0.16, 0], clay => {
    clay.ball([0, 0.34, 0], [0.48, 0.4, 0.45], SNOW);
    clay.ball([0, 0.84, 0], [0.34, 0.3, 0.32], SNOW);
    clay.ball([0, 0.36, 0.1], [0.36, 0.34, 0.385], APRON);
    clay.ball([0, 0.8, 0.09], [0.22, 0.24, 0.26], APRON);
    clay.ring([0, 0.6, 0], 0.325, 0.03, CREAM, { rot: [Math.PI / 2, 0, 0], scale: [1, 0.95, 1] });
    clay.block([0.14, 0.34, 0.47], [0.2, 0.17, 0.05], 0.025, CREAM, { rot: [-0.05, 0.25, 0] });
    clay.ball([0.14, 0.43, 0.49], [0.08, 0.06, 0.03], 0xffd75c);
    clay.ring([0, 1.04, 0], 0.21, 0.06, 0xe05a7a, { rot: [Math.PI / 2, 0, 0] });
    clay.worm([[-0.12, 1.02, 0.2], [-0.18, 0.86, 0.31], [-0.17, 0.72, 0.36]], [0.05, 0.055, 0.06], 0xe05a7a);
  });
  addArms(flurry, {
    shoulder: [0.28, 1.06], reach: 0.5, thick: 0.05, colour: 0x7d4726, hand: 0x5b8fd6,
    extras: (clay, side, wrist) => {
      if (side < 0) {
        clay.worm([[wrist[0], wrist[1] - 0.12, wrist[2]], [wrist[0] - 0.04, wrist[1] + 0.2, wrist[2] + 0.16]], [0.02], 0xa9683a, { lump: 0 });
        for (const [x, y, size] of [[0, 0.24, 0.1], [0.06, 0.32, 0.08], [-0.07, 0.33, 0.08], [0, 0.4, 0.08]]) {
          clay.ball([wrist[0] - 0.04 + x, wrist[1] + y, wrist[2] + 0.18], size, 0xf6a6c8, { lump: 0.03 });
        }
      }
    },
  });
  flurry.part('head', [0, 1.24, 0.01], clay => {
    const front = onBall([0, 0.24, 0], [0.31, 0.29, 0.29]);
    clay.ball([0, 0.24, 0], [0.31, 0.29, 0.29], SNOW);
    clay.worm([[0, 0.21, 0.27], [0.01, 0.2, 0.38], [0.01, 0.17, 0.5]], [0.05, 0.036, 0.01], CARROT);
    addCheeks(clay, 0.19, 0.15, front, 0.05, 0xf7b3c6);
    for (const side of [1, -1]) {
      clay.ring([side * 0.108, 0.29, 0.282], 0.075, 0.012, 0xf2b632, { rot: [0, side * 0.3, 0], lump: 0 });
    }
    clay.worm([[-0.035, 0.295, 0.3], [0, 0.305, 0.306], [0.035, 0.295, 0.3]], [0.01], 0xf2b632, { lump: 0 });
    clay.ball([0, 0.43, -0.03], [0.32, 0.15, 0.31], APRON);
    clay.fluff([0, 0.36, 0], 0.295, 0.05, 18, CREAM);
    clay.ball([0, 0.6, -0.03], 0.075, CREAM);
  });
  addFace(flurry, {
    eyes: { x: 0.108, y: 0.285, z: 0.258, size: 0.038, turn: 0.3 },
    brows: { y: 0.375, z: 0.262, width: 0.045, colour: COAL },
    mouth: { at: [0, 0.1, 0], width: 0.075, surface: onBall([0, 0.24, 0], [0.31, 0.29, 0.29]) },
  });
  return flurry;
}
