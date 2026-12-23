// Bramble, the cheerful head baker bear.
import * as THREE from '../lib/three.module.min.js';
import { Puppet } from './puppet.js';
import { addFace, onBall } from './faces.js';

const FUR = 0x9a5a2e;
const DARK_FUR = 0x7a4322;
const MUZZLE = 0xe9bf8d;
const APRON = 0xfdf3e3;
const RED = 0xc9282d;
const WHITE = 0xfffdf8;
const WOOD = 0xc88a4c;

export function createBramble(palette, detail) {
  const bramble = new Puppet(palette, detail, { stride: 0.5, bounce: 0.04, armSwing: 0.4, lean: 0.05, stepsPerUnit: 3 });
  bramble.wave = time => (time % 9 < 2.6 ? -2.3 + Math.sin(time * 9) * 0.22 : -0.55);
  legs(bramble);
  body(bramble);
  arms(bramble);
  head(bramble);
  return bramble;
}

function legs(bramble) {
  for (const [name, side] of [['legLeft', 1], ['legRight', -1]]) {
    bramble.part(name, [side * 0.27, 0.46, 0], clay => {
      clay.worm([[0, 0, 0], [0, -0.26, 0.02]], [0.2, 0.19], FUR);
      clay.ball([0, -0.34, 0.09], [0.2, 0.125, 0.26], FUR);
      for (const toe of [-0.1, 0, 0.1]) {
        clay.ball([toe, -0.34, 0.325 - Math.abs(toe) * 0.3], [0.045, 0.05, 0.04], DARK_FUR);
      }
    });
  }
}

function body(bramble) {
  bramble.part('body', [0, 0.92, 0], clay => {
    clay.ball([0, 0, 0], [0.62, 0.64, 0.56], FUR);
    clay.ball([0, 0.36, 0], [0.45, 0.34, 0.4], FUR);
    clay.ball([0, -0.12, -0.56], [0.13, 0.13, 0.11], DARK_FUR);
    const bib = new THREE.SphereGeometry(1, clay.segments(36), clay.segments(24), Math.PI / 2 - 0.95, 1.9, 0.98, 1.32);
    clay.add(bib, APRON, { scale: [0.65, 0.67, 0.595], lump: 0.006 });
    const hem = Array.from({ length: 9 }, (_, index) => {
      const angle = Math.PI / 2 - 0.95 + (index / 8) * 1.9;
      const polar = 2.3;
      return [-Math.cos(angle) * Math.sin(polar) * 0.655, Math.cos(polar) * 0.675, Math.sin(angle) * Math.sin(polar) * 0.6];
    });
    clay.worm(hem, [0.034, 0.034], RED, { lump: 0.004 });
    clay.ring([0, 0.02, 0], 0.655, 0.028, RED, { rot: [Math.PI / 2, 0, 0], scale: [1, 0.915, 1.5] });
    clay.block([0, -0.2, 0.585], [0.34, 0.22, 0.07], 0.03, RED, { rot: [0.24, 0, 0] });
    clay.ball([0.04, -0.09, 0.6], [0.1, 0.1, 0.03], 0xd89a54);
    for (const [x, y] of [[0.0, -0.055], [0.08, -0.06], [0.045, -0.02]]) {
      clay.ball([x, y, 0.632], 0.015, 0x4a2415);
    }
    clay.ring([0, 0.5, 0.01], 0.4, 0.075, RED, { rot: [Math.PI / 2 - 0.12, 0, 0] });
    clay.ball([0, 0.44, 0.45], [0.075, 0.07, 0.055], RED);
    clay.worm([[0.03, 0.42, 0.47], [0.13, 0.3, 0.55]], [0.045, 0.07], RED);
    clay.worm([[-0.03, 0.42, 0.47], [-0.12, 0.29, 0.55]], [0.045, 0.07], RED);
  });
}

function arms(bramble) {
  for (const [name, side] of [['armLeft', 1], ['armRight', -1]]) {
    bramble.part(name, [side * 0.46, 1.3, 0.02], clay => {
      clay.worm([[0, 0, 0], [side * 0.19, -0.2, 0.05], [side * 0.22, -0.46, 0.14]], [0.16, 0.16, 0.15], FUR);
      clay.ball([side * 0.22, -0.55, 0.17], [0.165, 0.16, 0.155], FUR);
      clay.ball([side * 0.2, -0.57, 0.3], [0.08, 0.07, 0.035], MUZZLE);
      if (side > 0) {
        clay.worm([[0.2, -0.82, 0.22], [0.21, -0.5, 0.34], [0.22, -0.16, 0.45]], [0.034, 0.032, 0.032], WOOD);
        clay.ball([0.222, -0.04, 0.485], [0.1, 0.14, 0.05], WOOD, { rot: [0.3, 0, 0] });
      }
    });
  }
}

function head(bramble) {
  bramble.part('head', [0, 1.48, 0.03], clay => {
    clay.ball([0, 0.3, 0], [0.47, 0.42, 0.41], FUR);
    clay.ball([0, 0.17, 0.06], [0.42, 0.28, 0.36], FUR);
    clay.ball([0, 0.19, 0.36], [0.215, 0.155, 0.15], MUZZLE);
    for (const side of [1, -1]) {
      clay.ball([side * 0.375, 0.58, -0.03], [0.145, 0.145, 0.085], FUR);
      clay.ball([side * 0.378, 0.58, 0.035], [0.088, 0.088, 0.04], MUZZLE);
      clay.ball([side * 0.3, 0.2, 0.29], [0.07, 0.05, 0.03], 0xd0704c, { rot: [0, side * 0.75, 0] });
    }
    clay.ball([-0.24, 0.28, 0.335], [0.045, 0.028, 0.012], WHITE, { rot: [0, -0.6, 0.4] });
    clay.turned([[0, 0], [0.27, 0], [0.275, 0.08], [0.27, 0.19], [0, 0.2]], WHITE, { at: [0, 0.62, -0.03], rot: [-0.08, 0, 0.06] });
    for (const [x, y, z, size] of [[0, 0.95, -0.05, 0.25], [0.2, 0.88, 0.05, 0.18], [-0.2, 0.89, 0.05, 0.19], [0.02, 0.88, 0.18, 0.18], [0.1, 0.89, -0.23, 0.18], [-0.13, 0.89, -0.22, 0.18]]) {
      clay.ball([x, y, z], [size, size * 0.85, size], WHITE);
    }
  });
  addFace(bramble, {
    eyes: { x: 0.165, y: 0.375, z: 0.365, size: 0.05, turn: 0.3 },
    brows: { y: 0.515, z: 0.335, width: 0.068, colour: DARK_FUR },
    mouth: {
      at: [0, 0.12, 0], width: 0.1, surface: onBall([0, 0.19, 0.36], [0.215, 0.155, 0.15]),
      resting: clay => {
        clay.worm([[0, 0.2, 0.505], [0, 0.145, 0.515]], [0.011, 0.011], 0x5a2c1a, { lump: 0 });
        clay.worm([[-0.11, 0.165, 0.47], [-0.06, 0.125, 0.5], [0, 0.145, 0.514], [0.06, 0.125, 0.5], [0.11, 0.165, 0.47]], [0.012, 0.015, 0.012, 0.015, 0.012], 0x5a2c1a, { lump: 0 });
      },
    },
    gloss: clay => clay.ball([0, 0.27, 0.5], [0.075, 0.055, 0.045], 0x2b1712, { lump: 0 }),
  });
}
