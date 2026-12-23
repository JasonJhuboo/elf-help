// The Fairy Forest and the moonbell grove, modelled in clay. Each builder draws one prop about its own origin.
import { BULBS, CREAM, DARK_WOOD, GOLD, LAMPLIGHT, PINE, RED, SNOW, STONE, WOOD } from './paint.js';

const GLASS = 0x8fd8f0;
const SHINING = 0xa8f4ff;
const MUSHROOM_LIGHTS = [0x8ff0d8, 0xc9a2ff, 0xffb3d9];
const BELLS = [0xe4483f, 0xf7cf3c, 0x4fb866, 0x4a94e0, 0xa678d8];

/** @type {Record<string, import('./scenery.js').Builder>} */
export const FOREST = {
  DarkCrystal: kit => crystal(kit, kit.ice, 0x5f7fb0),
  LightCrystal: shiningCrystal,
  FairyLights: fairyLights,
  MirrorStone: mirrorStone,
  ToadstoolHouse: toadstoolHouse,
  GlowMushrooms: glowMushrooms,
  OwlStump: owlStump,
  FallenTree: (kit, random) => lyingTree(kit, random, 0.42),
  FloatingTree: floatingTree,
  SnowTracks: snowTracks,
  Moonbells: moonbells,
  StandingStone: standingStone,
  FlourSacks: kit => flourSacks(kit, 0),
  FloatingSacks: floatingSacks,
};

function crystal({ clay, snow, ice }, glass, colour) {
  for (let rock = 0; rock < 8; rock++) {
    const angle = (rock / 8) * Math.PI * 2;
    clay.ball([Math.cos(angle) * 0.72, 0.1, Math.sin(angle) * 0.62], [0.3, 0.24 + (rock % 3) * 0.05, 0.27], STONE, { lump: 0.04 });
    snow.ball([Math.cos(angle) * 0.74, 0.3, Math.sin(angle) * 0.62], [0.2, 0.07, 0.17], SNOW);
  }
  const shards = [[0, 0, 2.3, 0.36, 0, 0], [-0.42, 0.12, 1.35, 0.23, 0.32, 0.1], [0.42, 0.08, 1.55, 0.25, -0.28, 0.08], [0.1, 0.4, 0.95, 0.19, -0.08, 0.35], [-0.2, -0.3, 1.5, 0.2, 0.16, -0.2]];
  for (const [x, z, height, wide, lean, tip] of shards) {
    glass.turned([[0, 0], [wide * 0.8, 0], [wide, height * 0.35], [wide * 0.92, height * 0.72], [wide * 0.3, height * 0.95], [0, height]], colour, { at: [x, 0.05, z], rot: [tip, 0, lean], lump: 0.02 });
    ice.ball([x, 0.12, z], [wide * 1.15, 0.12, wide * 1.15], GLASS);
  }
}

/** Lit from inside: glossy shards with a bright heart and glowing edges. */
function shiningCrystal(kit) {
  crystal(kit, kit.ice, SHINING);
  for (const [x, z, height, lean] of [[0, 0.3, 1.9, 0], [-0.52, 0.32, 1.05, 0.32], [0.54, 0.3, 1.2, -0.28]]) {
    kit.glow.worm([[0, 0.2, 0], [0, height * 0.6, 0.02], [0, height, -0.12]], [0.05, 0.09, 0.012], 0xe9fdff, { at: [x, 0, z], rot: [0, 0, lean], lump: 0 });
  }
}

/** Little lights hanging in the air. */
function fairyLights({ glow }, random) {
  for (let light = 0; light < 34; light++) {
    const angle = random() * Math.PI * 2;
    const reach = 2 + random() * 6.4;
    glow.ball([Math.cos(angle) * reach, 0.5 + random() * 2.2, Math.sin(angle) * reach], 0.035 + random() * 0.03, light % 3 ? LAMPLIGHT : MUSHROOM_LIGHTS[light % 2], { lump: 0 });
  }
}

function mirrorStone({ clay, snow, ice }) {
  clay.turned([[0, 0], [0.42, 0], [0.36, 0.2], [0.2, 0.34], [0, 0.36]], STONE, { lump: 0.04 });
  clay.worm([[0, 0.3, 0], [0.03, 0.62, 0]], [0.09, 0.07], WOOD);
  clay.ring([0, 1.06, 0], 0.42, 0.075, GOLD, { rot: [-0.18, 0, 0.12] });
  clay.ball([0, 1.06, -0.05], [0.42, 0.42, 0.05], DARK_WOOD, { rot: [-0.18, 0, 0.12] });
  ice.ball([0, 1.06, 0.015], [0.4, 0.4, 0.05], 0xd8f3ff, { rot: [-0.18, 0, 0.12], lump: 0 });
  snow.ball([0, 1.52, -0.08], [0.22, 0.07, 0.11], SNOW);
  snow.ball([0, 0, 0], [0.58, 0.13, 0.52], SNOW);
}

function toadstoolHouse({ clay, snow, glow }) {
  clay.turned([[0, 0], [0.95, 0], [0.86, 0.35], [0.76, 0.95], [0.86, 1.5], [0, 1.55]], CREAM, { lump: 0.03 });
  clay.turned([[0, 0], [1.1, 0], [1.42, 0.06], [1.36, 0.4], [0.95, 0.88], [0.4, 1.12], [0, 1.16]], RED, { at: [0, 1.38, 0], rot: [0.05, 0, -0.06] });
  for (const [angle, height, reach, size] of [[0.1, 0.42, 1.3, 0.2], [0.95, 0.62, 1.1, 0.15], [-0.75, 0.6, 1.14, 0.17], [1.75, 0.4, 1.32, 0.18], [-1.6, 0.42, 1.3, 0.15]]) {
    clay.ball([Math.sin(angle) * reach, 1.38 + height, Math.cos(angle) * reach], [size, size, size * 0.5], CREAM, { rot: [-0.7 * Math.cos(angle), angle, 0] });
  }
  snow.turned([[0, 0.98], [0.62, 0.86], [0.5, 1.12], [0.2, 1.26], [0, 1.28]], SNOW, { at: [0, 1.38, 0], lump: 0.04 });
  clay.ball([0.08, 0.5, 0.79], [0.3, 0.5, 0.12], DARK_WOOD);
  clay.ball([0.08, 0.48, 0.85], [0.23, 0.42, 0.11], 0x7d4fb0);
  clay.ball([0.2, 0.48, 0.96], 0.03, GOLD);
  for (const [x, z] of [[-0.48, 0.66], [0.6, 0.55]]) {
    glow.ball([x, 1.02, z], [0.13, 0.15, 0.07], LAMPLIGHT);
    clay.ring([x, 1.02, z + 0.04], 0.15, 0.035, WOOD, { rot: [0, x * 0.9, 0] });
  }
  snow.ball([0, 0, 0.1], [1.25, 0.15, 1.15], SNOW, { lump: 0.04 });
}

function glowMushrooms({ clay, snow, glow }, random) {
  const spots = [[0, 0, 0.62], [0.32, 0.12, 0.42], [-0.3, 0.14, 0.48], [0.1, 0.36, 0.28], [-0.12, -0.28, 0.36], [0.42, -0.2, 0.26]];
  spots.forEach(([x, z, height], index) => {
    const lean = (random() - 0.5) * 0.3;
    const wide = height * 0.42;
    clay.worm([[x, 0, z], [x + lean * 0.3, height, z]], [wide * 0.34, wide * 0.25], CREAM);
    glow.turned([[0, 0], [wide * 0.85, -0.02], [wide, 0.05], [wide * 0.7, wide * 0.6], [0, wide * 0.85]], MUSHROOM_LIGHTS[index % 3], { at: [x + lean * 0.3, height - 0.03, z], rot: [0, 0, -lean] });
  });
  snow.ball([0, 0, 0.05], [0.68, 0.1, 0.58], SNOW);
}

function owlStump({ clay, snow }) {
  clay.turned([[0, 0], [0.56, 0], [0.44, 0.14], [0.38, 0.48], [0.42, 0.62], [0, 0.64]], WOOD, { lump: 0.04 });
  clay.turned([[0, 0], [0.36, 0], [0, 0.02]], 0xd9a878, { at: [0, 0.63, 0] });
  for (const [x, z, turn] of [[0.62, 0.45, 0.4], [-0.55, 0.55, 2.1], [0.15, 0.8, 1.2], [-0.85, 0.05, 0.2]]) {
    clay.ball([x, 0.05, z], [0.14, 0.018, 0.04], turn > 1 ? 0xf0dcb8 : 0x94694a, { rot: [0, turn, 0.1], lump: 0 });
  }
  snow.ball([0, 0, 0], [0.8, 0.13, 0.7], SNOW);
}

/** A pine on its side, its top towards +x. */
function lyingTree({ clay, snow }, random, height) {
  const along = [0, 0, -Math.PI / 2];
  clay.worm([[-2.1, height, 0], [-0.9, height, 0]], [0.19, 0.16], DARK_WOOD);
  clay.ball([-2.13, height, 0], [0.04, 0.17, 0.17], 0xd9a878);
  for (const [radius, base, length] of [[0.82, -1.35, 0.95], [0.68, -0.75, 0.88], [0.52, -0.2, 0.8], [0.36, 0.32, 0.8]]) {
    clay.turned([[0, 0.02], [radius * 0.8, -0.03], [radius, 0.05], [radius * 0.78, length * 0.32], [radius * 0.36, length * 0.75], [0, length]], PINE, { at: [base, height, 0], rot: along, lump: 0.03 });
    snow.ball([base + length * 0.32, height + radius * 0.68, 0], [length * 0.34, radius * 0.26, radius * 0.6], SNOW, { rot: [0, 0, -0.55], lump: 0.04 });
  }
}

function floatingTree(kit, random) {
  lyingTree(kit, random, 2.3);
  sparkles(kit, random, 26, [2.2, 1.0, 0.9], 1.5);
}

/** Fairy dust drifting under something that floats. */
export function sparkles({ glow }, random, count, [wide, tall, deep], height) {
  for (let speck = 0; speck < count; speck++) {
    const at = [(random() - 0.5) * 2 * wide, height + (random() - 0.6) * 2 * tall, (random() - 0.5) * 2 * deep];
    glow.ball(at, 0.022 + random() * 0.028, [LAMPLIGHT, 0xffb3d9, 0xffffff][speck % 3], { lump: 0 });
  }
}

/** Two grooves in the snow, running along z. */
function snowTracks({ clay }, random, rise) {
  for (const side of [-0.36, 0.36]) {
    const line = Array.from({ length: 13 }, (_, step) => {
      const z = -4 + step * (8 / 12);
      const x = side + Math.sin(step * 0.7) * 0.05;
      return [x, rise(x, z) + 0.004, z];
    });
    clay.worm(line, [0.02, 0.055, 0.055, 0.02], 0x8fa3cf, { lump: 0 });
  }
}

/** Five giant bell flowers in a fan, the lowest note the biggest. */
function moonbells({ clay, snow, glow }) {
  BELLS.forEach((colour, index) => {
    const place = index - 2;
    const x = place * 0.66;
    const z = -Math.abs(place) * 0.22;
    const size = 1 - index * 0.09;
    const top = 2.25 - Math.abs(place) * 0.22;
    clay.worm([[x * 0.35, 0, -0.35], [x * 0.75, top * 0.7, -0.45 + z], [x, top + 0.12, -0.1 + z], [x + 0.02, top - 0.1, 0.18 + z]], [0.085, 0.065, 0.045, 0.04], 0x4f9a5c);
    clay.ball([x * 0.5 + 0.12, 0.35, -0.1], [0.12, 0.34, 0.03], 0x57a862, { rot: [0.3, 0, -0.5 - place * 0.15] });
    const profile = [[0.33, -0.66], [0.24, -0.5], [0.19, -0.28], [0.12, -0.08], [0, 0]].map(([radius, height]) => [radius * size, height * size]);
    clay.turned(profile, colour, { at: [x, top - 0.08, 0.2 + z], rot: [-0.16, 0, 0] });
    clay.ring([x, top - 0.08 - 0.65 * size, 0.3 * size + z], 0.32 * size, 0.035, CREAM, { rot: [Math.PI / 2 - 0.16, 0, 0] });
    glow.ball([x, top - 0.08 - 0.7 * size, 0.3 * size + z], 0.1 * size, LAMPLIGHT);
  });
  snow.ball([0, 0, -0.15], [1.5, 0.24, 0.85], SNOW, { lump: 0.04 });
}

function standingStone({ clay, snow, glow }, random) {
  clay.block([0, 0.8, 0], [0.72, 1.75, 0.42], 0.17, STONE, { rot: [0, 0, (random() - 0.5) * 0.14], lump: 0.05 });
  glow.ring([0, 1.0, 0.24], 0.13, 0.018, MUSHROOM_LIGHTS[0], { lump: 0 });
  glow.ball([0, 1.0, 0.24], [0.035, 0.035, 0.02], MUSHROOM_LIGHTS[0]);
  snow.ball([0, 1.7, 0], [0.34, 0.11, 0.23], SNOW);
  snow.ball([0, 0, 0], [0.62, 0.14, 0.48], SNOW);
}

function flourSacks({ clay }, lift) {
  const sack = (x, y, z, turn) => clay.placed([x, y + lift, z], turn, 1, inner => {
    inner.ball([0, 0.27, 0], [0.31, 0.3, 0.25], 0xe6d3ac, { lump: 0.035 });
    inner.ball([0, 0.57, 0], [0.13, 0.09, 0.11], 0xe6d3ac);
    inner.ring([0, 0.53, 0], 0.11, 0.028, RED, { rot: [Math.PI / 2, 0, 0] });
    inner.ball([0, 0.27, 0.235], [0.12, 0.1, 0.025], BULBS[1]);
  });
  sack(-0.3, 0, 0, 0.2);
  sack(0.32, 0, 0.06, -0.25);
  sack(0.02, 0.5 + lift * 0.25, -0.02, 0.05);
}

/** The sacks in the air, and what they were hiding. */
function floatingSacks(kit, random) {
  flourSacks(kit, 1.15);
  sparkles(kit, random, 18, [0.6, 0.45, 0.45], 1.1);
  const { clay, glow } = kit;
  clay.turned([[0, 0], [0.24, 0], [0.22, 0.02], [0, 0.03]], STONE);
  clay.turned([[0, 0], [0.16, 0], [0.165, 0.13], [0, 0.15]], 0xd98ac0, { at: [0, 0.03, 0] });
  clay.worm([[0, 0.17, 0], [0, 0.32, 0]], [0.018], CREAM);
  glow.ball([0, 0.36, 0], [0.018, 0.035, 0.018], LAMPLIGHT);
}
