// Snow Globe Village, outside and inside the biggest globe. Each builder draws one prop about its own origin.
import { CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, PINE, RED, SNOW, STONE, WOOD } from './paint.js';
import { sparkles } from './scenery-forest.js';
import { minecart, rails } from './scenery-tunnels.js';

const GLASS = 0xd6ecff;
const HOUSES = [[0xe58a7a, 0x2d8c86], [0xf0c65a, 0xb3363a], [0x8fbf8a, 0x7d4fb0], [0x8fb6e8, 0xc9282d]];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const GLOBES = {
  GreatGlobe: greatGlobe,
  GlobeStand: globeStand,
  PolishingCart: polishingCart,
  MushroomRing: mushroomRing,
  CartStop: cartStop,
  GlassDome: glassDome,
  ClockTower: kit => clockTower(kit, true),
  MemoryTower: memoryTower,
  TinyHouse: tinyHouse,
  GiantFlake: giantFlake,
};

function globeBase(clay, radius) {
  clay.turned([[0, 0], [radius * 1.02, 0], [radius * 1.08, 0.1 * radius], [radius * 0.92, 0.22 * radius], [radius * 0.86, 0.42 * radius], [radius * 0.92, 0.5 * radius], [0, 0.52 * radius]], WOOD, { lump: 0.02 });
  clay.ring([0, 0.3 * radius, 0], radius * 0.9, radius * 0.045, GOLD, { rot: [Math.PI / 2, 0, 0] });
}

/** A globe with something in it, and two shines on the glass. */
function globe({ clay, snow, glass, glow }, radius, inside) {
  globeBase(clay, radius);
  const middle = radius * 1.4;
  snow.ball([0, middle - radius * 0.62, 0], [radius * 0.74, radius * 0.24, radius * 0.74], SNOW, { lump: 0.02 });
  inside(middle - radius * 0.42);
  glass.ball([0, middle, 0], radius, GLASS, { lump: 0 });
  glow.worm([[-0.62, 0.5, 0.52], [-0.72, 0.28, 0.56], [-0.75, 0.05, 0.56]].map(([x, y, z]) => [x * radius, middle + y * radius, z * radius]), [0.012 * radius, 0.03 * radius, 0.012 * radius], 0x8fa8c8, { lump: 0 });
  glow.ball([-0.42 * radius, middle + 0.68 * radius, 0.5 * radius], 0.035 * radius, 0x8fa8c8, { lump: 0 });
}

function smallHouse({ clay, snow, glow }, at, size, [wall, roof]) {
  const [x, y, z] = at;
  clay.block([x, y + 0.3 * size, z], [0.62 * size, 0.6 * size, 0.55 * size], 0.05 * size, wall);
  clay.turned([[0, 0], [0.52 * size, 0], [0.26 * size, 0.28 * size], [0, 0.52 * size]], roof, { at: [x, y + 0.56 * size, z] });
  snow.turned([[0.3 * size, 0], [0.2 * size, 0.18 * size], [0, 0.36 * size]], SNOW, { at: [x, y + 0.77 * size, z] });
  glow.block([x, y + 0.33 * size, z + 0.28 * size], [0.17 * size, 0.2 * size, 0.03 * size], 0.01 * size, LAMPLIGHT);
}

function smallTree({ clay, snow }, [x, y, z], size) {
  for (const [radius, base] of [[0.3, 0.05], [0.23, 0.28], [0.15, 0.5]]) {
    clay.turned([[0, 0], [radius * size, 0], [radius * 0.5 * size, 0.2 * size], [0, 0.36 * size]], PINE, { at: [x, y + base * size, z] });
  }
  snow.ball([x, y + 0.82 * size, z], [0.09 * size, 0.08 * size, 0.09 * size], SNOW);
}

/** The memory globe, big enough to walk into once you are small enough. */
function greatGlobe(kit) {
  globe(kit, 2.1, floor => {
    kit.clay.block([0, floor + 0.75, -0.5], [0.6, 1.5, 0.6], 0.06, 0xd9b98a);
    kit.clay.turned([[0, 0], [0.5, 0], [0.2, 0.35], [0, 0.75]], 0x7d4fb0, { at: [0, floor + 1.5, -0.5] });
    kit.glow.ball([0, floor + 1.18, -0.18], [0.2, 0.2, 0.03], CREAM);
    smallHouse(kit, [-0.85, floor - 0.02, 0.1], 0.95, HOUSES[0]);
    smallHouse(kit, [0.85, floor - 0.02, 0.05], 0.95, HOUSES[1]);
    smallTree(kit, [-0.35, floor, 0.65], 0.7);
    smallTree(kit, [0.5, floor, 0.75], 0.55);
  });
  kit.clay.ball([0, 0.5, 1.98], [0.33, 0.42, 0.1], NIGHT, { lump: 0 });
  kit.clay.ring([0, 0.5, 2.02], 0.36, 0.06, GOLD, { scale: [1, 1.25, 1] });
}

function globeStand(kit, random) {
  const { clay, snow } = kit;
  clay.turned([[0, 0], [0.5, 0], [0.38, 0.1], [0.32, 0.5], [0.46, 0.62], [0, 0.63]], STONE, { lump: 0.03 });
  snow.ball([0, 0, 0], [0.75, 0.12, 0.7], SNOW);
  raised(kit, 0.6, () => globe(kit, 0.6, floor => {
    if (random() > 0.45) {
      smallHouse(kit, [0, floor - 0.02, 0], 0.7, HOUSES[Math.floor(random() * 4)]);
      smallTree(kit, [0.3, floor, 0.12], 0.4);
    } else {
      smallTree(kit, [0, floor - 0.02, 0], 0.9);
      smallTree(kit, [-0.28, floor, 0.16], 0.5);
    }
  }));
}

/** Lifts everything built inside off the ground. */
function raised(kit, height, build) {
  Object.values(kit).reduce((inner, part) => () => part.placed([0, height, 0], 0, 1, inner), build)();
}

function polishingCart(kit) {
  const { clay, glow } = kit;
  clay.block([0, 0.62, 0], [1.35, 0.1, 0.75], 0.04, PALE_WOOD);
  clay.block([0, 0.3, 0], [1.25, 0.08, 0.68], 0.03, WOOD);
  for (const x of [-0.6, 0.6]) {
    for (const z of [-0.3, 0.3]) {
      clay.worm([[x, 0.12, z], [x, 0.85, z]], [0.04], DARK_WOOD);
      clay.ball([x, 0.1, z], [0.05, 0.1, 0.1], NIGHT);
    }
  }
  for (const [x, colour] of [[-0.4, 0x8fd6e8], [-0.18, 0xf6a6c8], [0.04, 0xbfe08a]]) {
    clay.turned([[0, 0], [0.08, 0], [0.08, 0.2], [0.03, 0.26], [0.03, 0.32], [0, 0.33]], colour, { at: [x, 0.67, -0.1] });
    clay.ball([x, 1.02, -0.1], 0.04, GOLD);
  }
  clay.ball([0.4, 0.72, 0.08], [0.24, 0.07, 0.18], 0xffe58a, { lump: 0.05 });
  clay.ball([-0.1, 0.39, 0.05], [0.4, 0.09, 0.22], CREAM, { lump: 0.05 });
  glow.ball([0.6, 1.0, 0.3], [0.09, 0.12, 0.09], LAMPLIGHT);
}

/** Red for smaller and blue for bigger, or possibly the other way round. */
function mushroomRing({ clay, snow, glow }) {
  snow.ball([0, 0, 0], [0.85, 0.1, 0.8], SNOW);
  for (let index = 0; index < 8; index++) {
    const angle = (index / 8) * Math.PI * 2;
    const tall = index % 2 ? 0.34 : 0.58;
    const at = [Math.cos(angle) * 0.68, 0.05, Math.sin(angle) * 0.62];
    clay.worm([at, [at[0], tall, at[2]]], [0.07, 0.055], CREAM);
    clay.turned([[0, 0], [0.2, 0], [0.24, 0.05], [0.16, 0.16], [0, 0.22]], index % 2 ? 0x3f7fd0 : RED, { at: [at[0], tall - 0.03, at[2]] });
    for (const spot of [0, 2.1, 4.2]) {
      clay.ball([at[0] + Math.cos(spot) * 0.13, tall + 0.1, at[2] + Math.sin(spot) * 0.13], [0.04, 0.03, 0.04], 0xffffff);
    }
  }
  glow.ball([0, 0.12, 0], [0.3, 0.02, 0.28], 0x7f6ad0, { lump: 0 });
}

function cartStop({ clay, snow }) {
  rails(clay, -1.6, 1.6);
  minecart(clay);
  clay.worm([[0.95, 0, 0.7], [0.95, 1.35, 0.7]], [0.06, 0.05], DARK_WOOD);
  clay.block([0.95, 1.35, 0.76], [0.8, 0.36, 0.07], 0.03, PALE_WOOD, { rot: [0, 0, 0.05] });
  clay.worm([[0.72, 1.35, 0.81], [1.12, 1.37, 0.81]], [0.03], RED, { lump: 0 });
  clay.worm([[1.02, 1.47, 0.81], [1.16, 1.37, 0.81], [1.03, 1.26, 0.81]], [0.03], RED, { lump: 0 });
  snow.ball([0.95, 1.55, 0.74], [0.4, 0.06, 0.08], SNOW);
}

/** Seen from inside: the back of the glass and the wooden rim of the world. */
function glassDome({ clay, glow }) {
  clay.ring([0, -0.05, 0], 7.7, 0.42, WOOD, { rot: [Math.PI / 2, 0, 0], scale: [1, 1, 0.8] });
  clay.ring([0, 0.26, 0], 7.55, 0.12, GOLD, { rot: [Math.PI / 2, 0, 0] });
  glow.turned([[7.6, 0.2], [7.75, 1.4], [7.6, 3.0], [7.1, 5.0]], 0x34467c, { arc: 3.4, scale: [1, 1, -1], lump: 0 });
  for (const [angle, tall] of [[-0.75, 1.1], [-0.6, 0.5], [0.7, 0.9]]) {
    const at = height => [Math.sin(angle) * 7.45, height, -Math.cos(angle) * 7.45];
    glow.worm([at(1.0), at(1.0 + tall / 2), at(1.0 + tall)], [0.02, 0.06, 0.02], 0x9db8e0, { lump: 0 });
  }
}

function clockTower({ clay, snow, glow }, keyIsStuck) {
  clay.block([0, 1.5, 0], [1.6, 3.0, 1.5], 0.1, 0xd9b98a, { lump: 0.02 });
  for (const side of [1, -1]) {
    clay.block([side * 0.78, 1.5, 0.72], [0.2, 3.05, 0.2], 0.06, CREAM);
  }
  clay.block([0, 3.02, 0], [1.95, 0.2, 1.85], 0.07, WOOD);
  clay.turned([[0, 0], [1.25, 0], [0.7, 0.55], [0.28, 1.2], [0, 1.6]], 0x7d4fb0, { at: [0, 3.1, 0] });
  snow.turned([[0.62, 0], [0.32, 0.5], [0, 0.95]], SNOW, { at: [0, 3.82, 0], lump: 0.03 });
  glow.ball([0, 2.3, 0.76], [0.48, 0.48, 0.05], 0xffe9b0, { lump: 0 });
  clay.ring([0, 2.3, 0.78], 0.5, 0.07, GOLD);
  clay.worm([[0, 2.3, 0.84], [0, 2.62, 0.84]], [0.03], NIGHT, { lump: 0 });
  clay.worm([[0, 2.3, 0.84], [0.2, 2.18, 0.84]], [0.035], NIGHT, { lump: 0 });
  clay.ball([0, 0.62, 0.72], [0.42, 0.75, 0.08], DARK_WOOD, { lump: 0 });
  clay.ring([0, 0.72, 0.8], 0.13, 0.04, GOLD);
  if (keyIsStuck) {
    clay.ring([0.52, 2.72, 0.98], 0.17, 0.05, GOLD);
    clay.worm([[0.52, 2.55, 0.98], [0.5, 2.0, 1.0]], [0.045], GOLD);
    clay.worm([[0.5, 2.06, 1.0], [0.68, 2.04, 1.0]], [0.04], GOLD);
    clay.worm([[0.5, 2.22, 1.0], [0.64, 2.2, 1.0]], [0.04], GOLD);
  }
}

/** The globe remembers: a glowing round picture of a sledge, with a big round driver in a puffy hat. */
function memoryTower(kit, random) {
  clockTower(kit, false);
  const { clay, glow } = kit;
  const shadow = 0x2a2658;
  glow.ball([0, 1.75, 1.35], [1.45, 1.45, 0.05], 0x7f9fd8, { lump: 0 });
  clay.worm([[-0.95, 0.98, 1.45], [0.4, 0.95, 1.45], [0.88, 1.02, 1.45], [1.02, 1.25, 1.45]], [0.045], shadow, { lump: 0 });
  clay.block([-0.35, 1.2, 1.45], [1.05, 0.26, 0.06], 0.03, shadow, { lump: 0 });
  clay.ball([-0.62, 1.42, 1.45], [0.3, 0.2, 0.04], shadow, { lump: 0 });
  clay.ball([0.18, 1.6, 1.45], [0.38, 0.42, 0.05], shadow, { lump: 0 });
  clay.ball([0.24, 2.1, 1.45], [0.24, 0.23, 0.05], shadow, { lump: 0 });
  for (const [x, y, size] of [[0.06, 2.42, 0.15], [0.24, 2.5, 0.18], [0.42, 2.41, 0.15]]) {
    clay.ball([x, y, 1.45], [size, size, 0.04], shadow, { lump: 0 });
  }
  clay.worm([[0.4, 1.7, 1.45], [0.75, 1.5, 1.45]], [0.08, 0.06], shadow, { lump: 0 });
  sparkles(kit, random, 40, [1.8, 1.4, 0.5], 1.9);
}

function tinyHouse({ clay, snow, glow }, random) {
  const [wall, roof] = HOUSES[Math.floor(random() * HOUSES.length)];
  clay.block([0, 0.75, 0], [1.6, 1.5, 1.35], 0.12, wall, { lump: 0.02 });
  for (const side of [1, -1]) {
    clay.block([side * 0.52, 1.85, 0], [1.4, 0.15, 1.75], 0.06, roof, { rot: [0, 0, side * -0.72] });
    snow.block([side * 0.5, 1.97, 0], [1.25, 0.17, 1.65], 0.08, SNOW, { rot: [0, 0, side * -0.72], lump: 0.03 });
    glow.block([side * 0.48, 0.95, 0.68], [0.36, 0.4, 0.05], 0.02, LAMPLIGHT);
    clay.block([side * 0.48, 0.95, 0.71], [0.05, 0.42, 0.04], 0.015, CREAM);
    clay.block([side * 0.48, 0.72, 0.74], [0.5, 0.1, 0.14], 0.03, CREAM);
  }
  clay.block([0, 1.62, 0], [0.95, 0.7, 1.3], 0.1, wall, { lump: 0.02 });
  clay.block([0, 0.52, 0.68], [0.4, 0.95, 0.09], 0.04, roof);
  clay.ball([0.12, 0.52, 0.74], 0.035, GOLD);
  clay.ring([0, 1.62, 0.68], 0.15, 0.05, PINE);
  clay.ball([0, 1.47, 0.72], 0.045, RED);
}

/** A single snowflake, as big as a dinner table to someone this small. */
function giantFlake({ ice, snow }) {
  snow.ball([0, 0, 0], [0.75, 0.09, 0.7], SNOW);
  for (let arm = 0; arm < 6; arm++) {
    const angle = (arm / 6) * Math.PI * 2;
    ice.placed([0, 0.2, 0], angle, 1, flake => {
      flake.worm([[0, 0, 0], [0.72, 0.12, 0]], [0.07, 0.05], 0xcfeafa, { lump: 0 });
      for (const side of [1, -1]) {
        flake.worm([[0.4, 0.07, 0], [0.58, 0.1, side * 0.2]], [0.045, 0.035], 0xb4dcf4, { lump: 0 });
      }
    });
  }
  ice.ball([0, 0.2, 0], [0.16, 0.09, 0.16], 0xe4f5ff, { lump: 0 });
}
