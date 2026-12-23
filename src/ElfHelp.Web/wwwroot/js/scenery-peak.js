// The top of Aurora Peak, modelled in clay. Each builder draws one prop about its own origin.
import * as THREE from '../lib/three.module.min.js';
import { CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, RED, SNOW, STONE, WOOD } from './paint.js';

const PANES = ['PBGGBP', 'BYPPYB', 'GPYYPG', 'BYPPYB', 'PBGGBP'];
const DULL = { P: 0xaebdd2, B: 0xa3b6d0, G: 0xb6c6d8, Y: 0xc0cddc };
const BRIGHT = { P: 0xd8578f, B: 0x3f86d8, G: 0x3fae6a, Y: 0xe0aa2c };
/** From the bottom of a curtain of light to the top, where it fades into the sky. */
const CURTAIN = [0x1f7f5c, 0x2fb07c, 0x2a9a86, 0x2a7f9c, 0x4a5fae, 0x6a48a6, 0x4a3f86, 0x2c3568];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const PEAK = {
  Observatory: observatory,
  HootsPost: hootsPost,
  StarChart: starChart,
  DullWindow: kit => iceWindow(kit, false),
  BrightWindow: kit => iceWindow(kit, true),
  Aurora: aurora,
  LightTrail: lightTrail,
  PeakRocks: peakRocks,
};

function observatory({ clay, snow, glow }) {
  clay.turned([[0, 0], [1.75, 0], [1.68, 0.2], [1.6, 1.5], [1.7, 1.62], [0, 1.65]], STONE, { lump: 0.04 });
  clay.ring([0, 1.62, 0], 1.68, 0.1, GOLD, { rot: [Math.PI / 2, 0, 0] });
  clay.ball([0, 1.65, 0], [1.58, 1.4, 1.58], 0x3f5fa8, { lump: 0.02 });
  clay.placed([0, 1.65, 0], 0, 1, dome => {
    dome.worm([[0, 0.25, 1.56], [0, 0.95, 1.2], [0, 1.38, 0.45]], [0.3, 0.3, 0.2], NIGHT);
    dome.worm([[0, 0.55, 0.9], [0, 1.15, 1.75]], [0.26, 0.21], GOLD);
    dome.ring([0, 1.17, 1.78], 0.22, 0.05, CREAM, { rot: [-0.62, 0, 0] });
    dome.ball([0, 1.18, 1.79], [0.17, 0.17, 0.05], 0x9fd6ea, { rot: [-0.62, 0, 0] });
  });
  for (const side of [1, -1]) {
    snow.ball([side * 0.72, 2.62, -0.35], [0.7, 0.34, 0.85], SNOW, { rot: [0, 0, side * -0.55], lump: 0.05 });
    glow.ball([side * 0.95, 0.95, 1.33], [0.2, 0.26, 0.05], LAMPLIGHT, { rot: [0, side * 0.62, 0] });
    clay.ring([side * 0.95, 0.95, 1.35], 0.23, 0.05, CREAM, { rot: [0, side * 0.62, 0], scale: [1, 1.25, 1] });
  }
  clay.ball([0, 0.55, 1.62], [0.42, 0.72, 0.1], DARK_WOOD, { lump: 0 });
  clay.ball([0.2, 0.55, 1.73], 0.045, GOLD);
  snow.ball([0, 0, 0.1], [2.05, 0.2, 1.95], SNOW, { lump: 0.05 });
}

/** As high as the owl's perch in the forest. */
function hootsPost({ clay, snow }) {
  clay.turned([[0, 0], [0.34, 0], [0.27, 0.12], [0.25, 0.5], [0.34, 0.6], [0, 0.64]], WOOD, { lump: 0.03 });
  clay.block([0, 0.36, 0.27], [0.5, 0.24, 0.06], 0.03, CREAM);
  clay.ball([-0.12, 0.36, 0.31], [0.05, 0.05, 0.015], GOLD);
  clay.worm([[-0.02, 0.37, 0.31], [0.17, 0.36, 0.31]], [0.016], NIGHT, { lump: 0 });
  snow.ball([0, 0, 0], [0.55, 0.12, 0.5], SNOW);
}

function starChart({ clay, glow, snow }) {
  for (const side of [1, -1]) {
    clay.worm([[side * 0.55, 0, 0.18], [side * 0.3, 1.75, -0.12]], [0.05, 0.04], WOOD);
  }
  clay.worm([[0, 0, -0.6], [0, 1.6, -0.14]], [0.05, 0.04], WOOD);
  clay.placed([0, 1.05, 0.05], 0, 1, board => {
    board.block([0, 0, 0], [1.35, 1.05, 0.07], 0.03, PALE_WOOD, { rot: [-0.17, 0, 0] });
    board.block([0, 0.005, 0.035], [1.2, 0.9, 0.05], 0.02, 0x222c63, { rot: [-0.17, 0, 0] });
  });
  const stars = [[-0.22, 0.12], [-0.42, 0.34], [-0.2, 0.26], [0, 0.36], [-0.44, 0.02], [-0.14, -0.08], [0.3, -0.04], [0.45, 0.1], [-0.24, -0.36], [0.38, -0.36], [0.1, -0.16]];
  for (const [x, y] of stars) {
    glow.ball([x, 1.06 + y, 0.12 - y * 0.17], [0.028, 0.028, 0.012], 0xffeeb0, { lump: 0 });
  }
  snow.ball([0, 0, 0], [0.75, 0.09, 0.45], SNOW);
}

/** A great pane of ice in a stone arch, grey until its colours come back. */
function iceWindow({ clay, snow, glow, ice }, isBright) {
  for (const side of [1, -1]) {
    clay.turned([[0, 0], [0.34, 0], [0.26, 0.15], [0.22, 2.5], [0.3, 2.62], [0, 2.7]], STONE, { at: [side * 1.45, 0, 0], lump: 0.04 });
    snow.ball([side * 1.45, 2.7, 0], [0.32, 0.13, 0.3], SNOW);
  }
  clay.block([0, 0.2, 0], [2.8, 0.36, 0.42], 0.1, STONE, { lump: 0.04 });
  clay.worm([[-1.4, 2.6, 0], [0, 3.05, 0], [1.4, 2.6, 0]], [0.17], 0x858aa0, { lump: 0.03 });
  snow.worm([[-1.1, 2.86, 0.02], [0, 3.2, 0.02], [1.1, 2.86, 0.02]], [0.1, 0.13, 0.1], SNOW, { lump: 0.03 });
  const panes = isBright ? glow : ice;
  PANES.forEach((row, down) => [...row].forEach((colour, across) => {
    const paint = (isBright ? BRIGHT : DULL)[colour];
    panes.block([-1.02 + across * 0.41, 2.4 - down * 0.44, 0], [0.37, 0.4, 0.1], 0.04, isBright ? dim(paint) : paint, { lump: 0.005 });
  }));
  clay.block([0, 1.52, -0.05], [2.55, 2.3, 0.05], 0.02, isBright ? 0x5a5478 : 0x7d8bab);
  snow.ball([0, 0, 0], [1.95, 0.17, 0.7], SNOW, { lump: 0.04 });
}

/** Glowing clay shines much brighter than it is painted, so its paint is mixed darker. */
function dim(colour, share = 0.72) {
  return [16, 8, 0].reduce((mixed, shift) => mixed | (Math.round(((colour >> shift) & 255) * share) << shift), 0);
}

/** Curtains of light, rising from behind the mountain in soft pleats. */
function aurora({ glow }) {
  hangCurtain(glow, { from: -14, to: 5, z: -1.8, tall: 4.2, sway: 0.9 });
  hangCurtain(glow, { from: -4, to: 15, z: -4.6, tall: 5.4, sway: 1.3 });
}

function hangCurtain(glow, { from, to, z, tall, sway }) {
  const step = 0.2;
  const hem = x => -1.9 + Math.sin(x * 0.8 + z) * 0.35;
  const deep = x => z + Math.sin(x * 0.75) * sway + Math.sin(x * 2.9) * 0.12;
  /** The curtain shrinks away to nothing at its ends. */
  const reach = x => tall * (0.85 + 0.15 * Math.sin(x * 1.1 + z * 2)) * THREE.MathUtils.smoothstep(Math.min(x - from, to - x), 0, 3.5);
  for (let x = from; x < to - step / 2; x += step) {
    const light = 0.62 + 0.2 * Math.sin(x * 2.9) + 0.1 * Math.sin(x * 7.3);
    CURTAIN.forEach((colour, band) => {
      const corner = (across, up) => [across, hem(across) + (reach(across) * up) / CURTAIN.length, deep(across)];
      glow.add(patch(corner(x, band), corner(x + step, band), corner(x + step, band + 1), corner(x, band + 1)), dim(colour, light), { lump: 0 });
    });
  }
}

/** A flat piece with these corners, going round from the bottom left. */
function patch(...corners) {
  const geometry = new THREE.BufferGeometry();
  geometry.setAttribute('position', new THREE.Float32BufferAttribute(corners.flat(), 3));
  geometry.setIndex([0, 1, 2, 0, 2, 3]);
  geometry.computeVertexNormals();
  return geometry;
}

/** Down the far side of the mountain, to a very small workshop with a red roof. */
function lightTrail({ clay, snow, glow }, random, rise) {
  const end = 25;
  const place = step => {
    const along = step / end;
    return [0.7 + along * 2.1, -along * 2.7 + Math.sin(along * 7) * 0.55];
  };
  for (let step = 0; step <= end; step++) {
    const [x, z] = place(step);
    glow.ball([x, rise(x, z) + 0.06, z], [0.085, 0.05, 0.085], step % 2 ? 0x59b98a : 0xc9a94a, { lump: 0 });
  }
  const [x, z] = place(end + 2);
  const y = rise(x, z);
  snow.ball([x, y, z], [0.7, 0.2, 0.55], SNOW, { lump: 0.03 });
  clay.block([x, y + 0.38, z], [0.75, 0.45, 0.5], 0.05, CREAM);
  for (const side of [1, -1]) {
    clay.block([x, y + 0.72, z + side * 0.16], [0.9, 0.08, 0.46], 0.03, RED, { rot: [side * 0.7, 0, 0] });
    glow.block([x + side * 0.2, y + 0.4, z + 0.26], [0.13, 0.15, 0.03], 0.01, LAMPLIGHT);
  }
  clay.block([x + 0.25, y + 0.95, z - 0.05], [0.13, 0.32, 0.13], 0.03, STONE);
}

/** Rocks round the edge, and posts with a rope, so that nobody goes too near. */
function peakRocks({ clay, snow }, random, rise) {
  for (let index = 0; index < 17; index++) {
    const angle = (index / 17) * Math.PI * 2 + random() * 0.12;
    const x = Math.sin(angle) * (8.2 + random() * 0.5);
    const z = Math.cos(angle) * (8.2 + random() * 0.5);
    if (Math.hypot(x + 4.9, z - 6.4) > 1.7 && Math.hypot(x - 8, z) > 2.4) {
      const size = 0.4 + random() * 0.45;
      clay.ball([x, rise(x, z) + size * 0.3, z], [size * 1.15, size, size], index % 2 ? 0x7d86a3 : 0x6f7898, { lump: 0.09 });
      snow.ball([x, rise(x, z) + size * 0.98, z], [size * 0.92, size * 0.5, size * 0.82], SNOW, { lump: 0.05 });
    }
  }
}
