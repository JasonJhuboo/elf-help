// Tansy, a fairy no taller than a boot, who never quite touches the ground.
import { addFace, onBall } from './faces.js';
import { addArms, addCheeks, addLegs } from './figures.js';
import { Puppet } from './puppet.js';

const SKIN = 0xb97a55;
const LILAC = 0xa678d8;
const PETAL = 0xf6a6c8;
const HAIR = 0x5a2f4e;
const LEAF = 0x57a862;
const GOLD = 0xffd257;
const WING = 0xc9f0ff;

export function createTansy(palette, detail) {
  const tansy = new Puppet(palette, detail, { stride: 0.3, bounce: 0.03, armSwing: 0.3, lean: 0.2, stepsPerUnit: 3 });
  addLegs(tansy, { hip: [0.065, 0.3], thick: 0.036, colour: SKIN, foot: LEAF, footSize: [0.05, 0.045, 0.08] });
  tansy.part('body', [0, 0.27, 0], clay => {
    for (let petal = 0; petal < 9; petal++) {
      const angle = (petal / 9) * Math.PI * 2;
      clay.ball([Math.cos(angle) * 0.13, 0.03, Math.sin(angle) * 0.13], [0.075, 0.025, 0.1], petal % 2 ? PETAL : LILAC, { rot: [0.5, Math.PI / 2 - angle, 0] });
    }
    clay.turned([[0, 0.0], [0.13, 0.02], [0.115, 0.12], [0.08, 0.2], [0.09, 0.27], [0.05, 0.33], [0, 0.34]], LILAC);
    clay.ring([0, 0.2, 0], 0.083, 0.016, LEAF, { rot: [Math.PI / 2, 0, 0] });
  });
  addArms(tansy, {
    shoulder: [0.085, 0.55], reach: 0.23, thick: 0.034, colour: SKIN, hand: SKIN,
    extras: (clay, side, wrist) => {
      if (side < 0) {
        clay.worm([[wrist[0], wrist[1] - 0.1, wrist[2]], [wrist[0] - 0.03, wrist[1] + 0.16, wrist[2] + 0.13]], [0.011], 0x8a5a38, { lump: 0 });
      }
    },
  });
  tansy.part('star', [0, 0, 0], clay => clay.ball([-0.128, -0.005, 0.2], 0.045, GOLD), { parent: 'armRight', material: palette.glow });
  tansy.parts.star.castShadow = false;
  tansy.part('head', [0, 0.6, 0], clay => {
    const front = onBall([0, 0.17, 0], [0.2, 0.185, 0.18]);
    clay.ball([0, 0.17, 0], [0.2, 0.185, 0.18], SKIN);
    clay.ball([0, 0.14, 0.182], [0.022, 0.02, 0.02], 0xa8694a);
    addCheeks(clay, 0.115, 0.11, front, 0.036, 0xd9705f);
    clay.ball([0, 0.215, -0.045], [0.215, 0.18, 0.175], HAIR);
    for (const side of [1, -1]) {
      clay.worm([[side * 0.17, 0.27, -0.03], [side * 0.27, 0.27, -0.03], [side * 0.29, 0.13, -0.02], [side * 0.25, 0.03, 0]], [0.07, 0.065, 0.055, 0.025], HAIR);
      clay.ring([side * 0.22, 0.28, -0.03], 0.055, 0.018, LEAF, { rot: [0, Math.PI / 2, 0] });
      clay.worm([[side * 0.18, 0.16, 0], [side * 0.27, 0.215, -0.01]], [0.034, 0.008], SKIN);
      clay.ball([side * 0.075, 0.3, 0.115], [0.085, 0.045, 0.05], HAIR, { rot: [0, 0, -side * 0.35] });
    }
    for (let petal = 0; petal < 6; petal++) {
      const angle = (petal / 6) * Math.PI * 2;
      clay.ball([0.07 + Math.cos(angle) * 0.052, 0.375, 0.04 + Math.sin(angle) * 0.052], [0.036, 0.018, 0.036], PETAL);
    }
    clay.ball([0.07, 0.39, 0.04], 0.028, GOLD);
  });
  addFace(tansy, {
    eyes: { x: 0.072, y: 0.18, z: 0.162, size: 0.034, turn: 0.35 },
    brows: { y: 0.255, z: 0.158, width: 0.03, colour: HAIR },
    mouth: { at: [0, 0.085, 0], width: 0.048, surface: onBall([0, 0.17, 0], [0.2, 0.185, 0.18]) },
  });
  wings(tansy);
  tansy.hover = 0.42;
  tansy.flourish = time => {
    tansy.frame.position.y += tansy.hover + Math.sin(time * 2.4) * 0.05;
    const beat = Math.sin(time * 17) * 0.38;
    tansy.parts.wingLeft.rotation.y = 0.45 + beat;
    tansy.parts.wingRight.rotation.y = -0.45 - beat;
  };
  return tansy;
}

function wings(tansy) {
  for (const [name, side] of [['wingLeft', 1], ['wingRight', -1]]) {
    tansy.part(name, [side * 0.03, 0.5, -0.09], clay => {
      clay.ball([side * 0.2, 0.13, 0], [0.2, 0.115, 0.014], WING, { rot: [0, 0, side * 0.65] });
      clay.ball([side * 0.15, -0.075, 0], [0.14, 0.08, 0.013], PETAL, { rot: [0, 0, -side * 0.5] });
      clay.ball([side * 0.23, 0.155, 0.012], [0.09, 0.045, 0.008], 0xffffff, { rot: [0, 0, side * 0.65] });
    });
  }
}
