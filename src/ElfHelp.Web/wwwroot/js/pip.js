// Pip, the newest elf in Santa's workshop.
import { Puppet } from './puppet.js';
import { addFace, onBall } from './faces.js';

const SKIN = 0xf2b48c;
const BLUSH = 0xe8806f;
const RED = 0xc9282d;
const CREAM = 0xfff6e4;
const GOLD = 0xf2b632;
const BOOT = 0x7a3b22;
const HAIR = 0xb4541f;

/** Cloth and trim for each outfit; the names match Outfit in the rules. */
const OUTFITS = {
  Green: { cloth: 0x2f8f4e, dark: 0x1f6b3b, scarf: RED },
  Red: { cloth: 0xc9343a, dark: 0x9a2029, scarf: 0x2f8f4e },
  Blue: { cloth: 0x3478c4, dark: 0x23579a, scarf: GOLD },
  Purple: { cloth: 0x8450b8, dark: 0x613592, scarf: 0x2fa39a },
};

export function createPip(palette, detail, outfit = 'Green') {
  const wear = OUTFITS[outfit];
  const pip = new Puppet(palette, detail, { stride: 0.85, bounce: 0.05, armSwing: 0.8, lean: 0.1, stepsPerUnit: 4.6 });
  legs(pip);
  body(pip, wear);
  arms(pip, wear);
  head(pip);
  hat(pip, wear);
  lantern(pip);
  skates(pip);
  return pip;
}

function legs(pip) {
  for (const [name, side] of [['legLeft', 1], ['legRight', -1]]) {
    pip.part(name, [side * 0.105, 0.42, 0], clay => {
      for (let band = 0; band < 5; band++) {
        clay.ring([0, -0.06 - band * 0.05, 0], 0.036, 0.034, band % 2 ? CREAM : RED, { rot: [Math.PI / 2, 0, 0] });
      }
      clay.ball([0, -0.345, 0.045], [0.088, 0.07, 0.125], BOOT);
      clay.worm([[0, -0.36, 0.12], [0, -0.345, 0.2], [0, -0.28, 0.235], [0, -0.245, 0.2]], [0.055, 0.042, 0.03, 0.022], BOOT);
      clay.ball([0, -0.245, 0.19], 0.032, GOLD);
      clay.ring([0, -0.285, 0], 0.062, 0.026, CREAM, { rot: [Math.PI / 2, 0, 0] });
    });
  }
}

function body(pip, { cloth, scarf }) {
  pip.part('body', [0, 0.36, 0], clay => {
    clay.turned([[0, 0.02], [0.2, 0.0], [0.262, 0.03], [0.235, 0.14], [0.19, 0.25], [0.165, 0.35], [0.12, 0.43], [0, 0.46]], cloth);
    clay.fluff([0, 0.03, 0], 0.235, 0.046, 18, CREAM);
    clay.ring([0, 0.2, 0], 0.198, 0.027, BOOT, { rot: [Math.PI / 2, 0, 0], scale: [1, 1, 1.25] });
    clay.block([0, 0.2, 0.222], [0.1, 0.085, 0.035], 0.017, GOLD);
    clay.block([0, 0.2, 0.236], [0.05, 0.038, 0.02], 0.009, BOOT);
    clay.ball([0, 0.32, 0.168], 0.02, GOLD);
    clay.ring([0, 0.41, 0], 0.115, 0.045, scarf, { rot: [Math.PI / 2 - 0.08, 0, 0] });
    clay.worm([[0.08, 0.41, 0.13], [0.12, 0.33, 0.205], [0.13, 0.22, 0.25]], [0.042, 0.046, 0.05], scarf);
    clay.worm([[0.075, 0.27, 0.232], [0.182, 0.268, 0.226]], [0.02, 0.02], CREAM);
  });
}

function arms(pip, { cloth, scarf }) {
  for (const [name, side] of [['armLeft', 1], ['armRight', -1]]) {
    pip.part(name, [side * 0.165, 0.7, 0], clay => {
      clay.worm([[0, 0, 0], [side * 0.075, -0.09, 0.01], [side * 0.105, -0.2, 0.045]], [0.058, 0.054, 0.062], cloth);
      clay.ring([side * 0.108, -0.205, 0.048], 0.045, 0.026, CREAM, { rot: [Math.PI / 2 + 0.3, side * 0.2, 0] });
      clay.ball([side * 0.115, -0.262, 0.062], [0.056, 0.062, 0.056], scarf);
      clay.ball([side * 0.07, -0.245, 0.098], [0.024, 0.034, 0.024], scarf);
    });
  }
}

function head(pip) {
  pip.part('head', [0, 0.8, 0], clay => {
    clay.ball([0, 0.245, 0], [0.292, 0.268, 0.268], SKIN);
    clay.ball([0, 0.15, 0.03], [0.225, 0.15, 0.215], SKIN);
    clay.ball([0, 0.205, 0.283], [0.042, 0.038, 0.036], 0xee9f78);
    for (const side of [1, -1]) {
      clay.worm([[side * 0.25, 0.235, -0.01], [side * 0.36, 0.265, -0.03], [side * 0.475, 0.345, -0.06]], [0.075, 0.058, 0.014], SKIN, { lump: 0.005 });
      clay.worm([[side * 0.285, 0.243, 0.05], [side * 0.36, 0.27, 0.02], [side * 0.42, 0.306, -0.018]], [0.032, 0.03, 0.008], BLUSH, { lump: 0 });
      clay.ball([side * 0.172, 0.145, 0.2], [0.05, 0.036, 0.02], BLUSH, { rot: [0.15, side * 0.65, 0] });
      clay.ball([side * 0.235, 0.315, 0.075], [0.055, 0.1, 0.07], HAIR);
    }
    clay.ball([0, 0.2, -0.16], [0.24, 0.2, 0.15], HAIR);
    for (const [x, y, size] of [[-0.12, 0.415, 0.06], [-0.035, 0.43, 0.065], [0.055, 0.422, 0.06], [0.14, 0.4, 0.052]]) {
      clay.ball([x, y, 0.2], [size, 0.045, 0.045], HAIR, { rot: [0, 0, -0.35] });
    }
  });
  addFace(pip, {
    eyes: { x: 0.1, y: 0.258, z: 0.24, size: 0.043, turn: 0.36 },
    brows: { y: 0.372, z: 0.228, width: 0.05, colour: HAIR },
    mouth: {
      at: [0, 0.13, 0], width: 0.07, surface: onBall([0, 0.15, 0.03], [0.225, 0.15, 0.215]),
    },
  });
}

function hat(pip, { cloth, dark }) {
  pip.part('hat', [0, 0.41, -0.02], clay => {
    clay.turned([[0.0, 0.0], [0.285, 0.0], [0.275, 0.07], [0.225, 0.17], [0.165, 0.27], [0.12, 0.34], [0, 0.4]], cloth);
    clay.fluff([0, 0.02, 0], 0.272, 0.058, 17, CREAM);
    clay.ring([0, 0.1, 0], 0.252, 0.024, dark, { rot: [Math.PI / 2, 0, 0] });
  }, { parent: 'head' });
  pip.parts.hat.rotation.x = -0.1;
  pip.part('tip', [0, 0.32, 0], clay => {
    clay.worm([[0, -0.03, 0], [0.03, 0.09, -0.02], [0.13, 0.16, -0.03], [0.25, 0.12, -0.02], [0.3, 0.02, 0]], [0.128, 0.098, 0.074, 0.05, 0.034], cloth);
    clay.ball([0.31, -0.035, 0.005], 0.055, GOLD);
    clay.ball([0.31, -0.085, 0.01], 0.018, BOOT);
  }, { parent: 'hat' });
}

/** Won in chapter 3 and worn only on ice. */
function skates(pip) {
  for (const [name, leg] of [['skateLeft', 'legLeft'], ['skateRight', 'legRight']]) {
    pip.part(name, [0, -0.4, 0.05], clay => {
      clay.worm([[0, -0.05, -0.15], [0, -0.055, 0.16], [0, 0.0, 0.25]], [0.02, 0.02, 0.014], 0xcfdbe8, { lump: 0 });
      for (const z of [-0.08, 0.1]) clay.worm([[0, -0.05, z], [0, 0.02, z]], [0.018], 0x8fa3b8, { lump: 0 });
      clay.ring([0, 0.06, -0.02], 0.082, 0.018, 0x3478c4, { rot: [Math.PI / 2, 0, 0], scale: [1, 1.25, 1] });
    }, { parent: leg });
    pip.parts[name].visible = false;
  }
}

/** Won in chapter 1; hidden until then. */
function lantern(pip) {
  pip.part('lantern', [0.125, -0.3, 0.09], clay => {
    clay.ring([0, -0.02, 0], 0.045, 0.011, BOOT);
    clay.turned([[0, 0], [0.075, 0], [0.035, 0.05], [0, 0.055]], GOLD, { at: [0, -0.115, 0] });
    clay.turned([[0, 0], [0.075, 0], [0.075, 0.025], [0, 0.03]], GOLD, { at: [0, -0.255, 0] });
    for (const side of [1, -1]) clay.worm([[side * 0.06, -0.24, 0], [side * 0.06, -0.11, 0]], [0.01], GOLD);
  }, { parent: 'armLeft' });
  pip.part('flame', [0, -0.175, 0], clay => clay.ball([0, 0, 0], [0.045, 0.058, 0.045], 0xffd27a), { parent: 'lantern', material: pip.palette.glow });
  pip.parts.flame.castShadow = false;
  pip.parts.lantern.visible = false;
}
