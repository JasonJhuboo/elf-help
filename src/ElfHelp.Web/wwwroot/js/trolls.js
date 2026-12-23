// Grub and Nub, two trolls who look guilty of everything and are guilty of very little.
import { addFace, onBall } from './faces.js';
import { addArms, addCheeks, addLegs } from './figures.js';
import { Puppet } from './puppet.js';

const PATCH = 0xd9a441;
const TOOTH = 0xfff3d6;

export const createGrub = (palette, detail) => createTroll(palette, detail, { skin: 0x7fa65a, dark: 0x648a45, hair: 0xd8562f, tunic: 0x7a5434, size: 1, tuft: 5 });
export const createNub = (palette, detail) => createTroll(palette, detail, { skin: 0x6f9cae, dark: 0x557f92, hair: 0x5b3f86, tunic: 0x8a3f4c, size: 0.72, tuft: 3 });

function createTroll(palette, detail, { skin, dark, hair, tunic, size, tuft }) {
  const troll = new Puppet(palette, detail, { stride: 0.5, bounce: 0.07, armSwing: 0.6, lean: 0.12, stepsPerUnit: 3.4 / size });
  addLegs(troll, { hip: [0.2, 0.34], thick: 0.13, colour: skin, foot: dark, footSize: [0.17, 0.11, 0.25] });
  troll.part('body', [0, 0.72, 0], clay => {
    clay.ball([0, 0, 0], [0.48, 0.46, 0.42], skin);
    clay.turned([[0, -0.36], [0.44, -0.36], [0.52, -0.3], [0.51, -0.02], [0.43, 0.28], [0.3, 0.42], [0, 0.44]], tunic, { scale: [1, 1, 0.88], lump: 0.03 });
    clay.block([0.2, -0.12, 0.43], [0.18, 0.18, 0.05], 0.022, PATCH, { rot: [0, 0.42, 0.2] });
    clay.ring([0, 0.0, 0], 0.505, 0.035, 0xc8a676, { rot: [Math.PI / 2, 0, 0], scale: [1, 0.89, 1] });
    clay.worm([[-0.06, 0.0, 0.46], [-0.12, -0.16, 0.48]], [0.032, 0.026], 0xc8a676);
  });
  addArms(troll, { shoulder: [0.38, 1.02], reach: 0.66, thick: 0.12, colour: skin, hand: skin });
  troll.part('head', [0, 1.08, 0.08], clay => {
    const front = onBall([0, 0.24, 0], [0.4, 0.32, 0.33]);
    clay.ball([0, 0.24, 0], [0.4, 0.32, 0.33], skin);
    clay.ball([0, 0.12, 0.06], [0.37, 0.2, 0.31], skin);
    clay.ball([0, 0.225, 0.4], [0.125, 0.105, 0.13], dark);
    addCheeks(clay, 0.25, 0.17, front, 0.07, 0xd98a6a);
    for (const side of [1, -1]) {
      clay.worm([[side * 0.34, 0.27, 0], [side * 0.5, 0.31, -0.02], [side * 0.62, 0.22, -0.03]], [0.1, 0.09, 0.03], skin);
      clay.ball([side * 0.48, 0.29, 0.055], [0.09, 0.05, 0.025], 0xd98a6a);
      clay.worm([[side * 0.13, 0.015, 0.355], [side * 0.14, 0.1, 0.385]], [0.032, 0.012], TOOTH, { lump: 0 });
      clay.ball([side * 0.2, 0.09, 0.32], 0.022, dark);
    }
    for (let lock = 0; lock < tuft; lock++) {
      const spread = tuft === 1 ? 0 : lock / (tuft - 1) - 0.5;
      clay.worm([[spread * 0.22, 0.5, 0], [spread * 0.42, 0.68, 0.02], [spread * 0.75, 0.8 - Math.abs(spread) * 0.2, 0.05]], [0.075, 0.06, 0.012], hair);
    }
  });
  addFace(troll, {
    eyes: { x: 0.15, y: 0.335, z: 0.292, size: 0.05, turn: 0.32 },
    brows: { y: 0.455, z: 0.27, width: 0.085, thick: 0.03, colour: hair },
    mouth: { at: [0, 0.055, 0], width: 0.1, surface: onBall([0, 0.12, 0.06], [0.37, 0.2, 0.31]) },
  });
  troll.root.scale.setScalar(size);
  return troll;
}
