// The harbour and the frozen bay beyond it, modelled in clay. Each builder draws one prop about its own origin.
import { CREAM, DARK_WOOD, GOLD, LAMPLIGHT, NIGHT, PALE_WOOD, RED, SNOW, STONE, TEAL, WOOD } from './paint.js';

const ICE = 0xb4dcec;
const BERG = 0xc4e8f8;
const FROST = 0xf2fbff;

/** @type {Record<string, import('./scenery.js').Builder>} */
export const HARBOUR = {
  SeaIce: seaIce,
  Jetty: jetty,
  HarbourHut: harbourHut,
  FlagMast: flagMast,
  FishCrates: fishCrates,
  SecretParcel: secretParcel,
  RowingBoat: rowingBoat,
  Lighthouse: lighthouse,
  Iceberg: iceberg,
  Igloo: igloo,
  FrozenBay: frozenBay,
  FishingHole: fishingHole,
  Receipt: receipt,
  SledgeTracks: sledgeTracks,
  Ribbon: ribbon,
};

/** Cracks, skate marks and drifts of snow scattered over an ellipse of ice whose surface is at zero. */
function iceDetails({ snow, ice }, random, across, deep, count) {
  const spot = () => {
    const angle = random() * Math.PI * 2;
    const reach = Math.sqrt(random()) * 0.88;
    return [Math.cos(angle) * across * reach, Math.sin(angle) * deep * reach];
  };
  for (let index = 0; index < count; index++) {
    const [x, z] = spot();
    const size = 0.5 + random() * 0.9;
    const bend = (random() - 0.5) * 0.7;
    ice.worm([[-size, 0, 0], [0, 0, bend * size], [size, 0, bend * 0.3]], [0.004, 0.017, 0.004], FROST, { at: [x, 0.004, z], rot: [0, random() * 3, 0], lump: 0 });
  }
  for (let index = 0; index < count * 0.6; index++) {
    const [x, z] = spot();
    const size = 0.35 + random() * 0.75;
    snow.ball([x, -0.02, z], [size * 1.5, 0.06, size * 0.8], SNOW, { rot: [0, random() * 3, 0], lump: 0.02 });
  }
}

function seaIce(kit, random) {
  kit.ice.ball([0, -0.1, 0], [27, 0.1, 9.4], ICE, { lump: 0 });
  iceDetails(kit, random, 16, 8.4, 46);
}

function frozenBay(kit, random) {
  kit.ice.ball([0, -0.1, 0], [10.6, 0.1, 10.6], ICE, { lump: 0 });
  iceDetails(kit, random, 9.4, 9.4, 40);
  const bank = 64;
  for (let index = 0; index < bank; index++) {
    const angle = (index / bank) * Math.PI * 2;
    const isOnTracks = Math.abs(index - bank * 0.625) < 1.5;
    const isUnderJetty = index < 2 || index > bank - 2;
    const size = isUnderJetty ? 0.12 : isOnTracks ? 0.27 : 0.52 + Math.sin(index * 2.3) * 0.16;
    const reach = 10.15 + Math.sin(index * 1.7) * 0.2;
    kit.snow.ball([Math.sin(angle) * reach, -0.02, Math.cos(angle) * reach], [size * 1.9, size * 0.62, size * 1.5], SNOW, { rot: [0, angle, 0], lump: 0.03 });
  }
  jettyPlanks(kit, 0, 7.9, 11.5, 0.12);
}

/** Planks from z to z, with posts along both sides. */
function jettyPlanks({ clay, snow }, x, from, to, height) {
  const planks = Math.round((to - from) / 0.3);
  for (let plank = 0; plank < planks; plank++) {
    const tone = [WOOD, PALE_WOOD, 0xb97845][plank % 3];
    clay.block([x + Math.sin(plank * 2.7) * 0.03, height - 0.05, from + (plank + 0.5) * 0.3], [1.95, 0.1, 0.27], 0.035, tone, { rot: [0, Math.sin(plank * 1.9) * 0.02, 0] });
  }
  for (let z = from + 0.15; z <= to; z += 1.45) {
    for (const side of [1, -1]) {
      clay.worm([[x + side * 1.0, -0.6, z], [x + side * 1.0, height + 0.42, z]], [0.1, 0.09], DARK_WOOD);
      snow.ball([x + side * 1.0, height + 0.5, z], [0.12, 0.07, 0.12], SNOW);
    }
  }
}

/** The prop stands at the shore; the planks run out over the ice, away from the camera. */
function jetty(kit) {
  jettyPlanks(kit, 0, -3.5, 0.9, 0.12);
  const { clay, glow } = kit;
  clay.ring([0.98, 0.42, -3.35], 0.14, 0.035, CREAM, { rot: [Math.PI / 2, 0, 0] });
  clay.worm([[-1.0, 0.5, -3.35], [-1.0, 1.55, -3.35], [-0.75, 1.72, -3.35]], [0.05, 0.045, 0.035], DARK_WOOD);
  glow.ball([-0.74, 1.5, -3.35], [0.11, 0.14, 0.11], LAMPLIGHT);
  clay.turned([[0, 0], [0.16, 0], [0.05, 0.12], [0, 0.13]], RED, { at: [-0.74, 1.6, -3.35] });
}

/** An old boat turned upside down on a cabin, with a round window and a crooked chimney. */
function harbourHut({ clay, snow, glow }) {
  clay.block([0, 0.72, 0], [2.5, 1.5, 1.9], 0.12, 0x4d8fb0);
  for (let plank = 0; plank < 9; plank++) {
    clay.block([-1.08 + plank * 0.27, 0.72, 0.95], [0.24, 1.42, 0.06], 0.025, plank % 2 ? 0x5a9fc0 : 0x4d8fb0);
  }
  clay.turned([[0, 0], [0.92, 0], [0.9, 0.05], [0.72, 0.3], [0.32, 0.55], [0, 0.62]], RED, { at: [0, 1.42, 0], scale: [1.95, 1.25, 1.35] });
  for (const [height, width] of [[1.46, 1.0]]) {
    clay.ring([0, height, 0], 0.92 * width, 0.045, CREAM, { rot: [Math.PI / 2, 0, 0], scale: [1.95, 1.35, 1] });
  }
  snow.turned([[0, 0.38], [0.62, 0.38], [0.58, 0.47], [0.3, 0.65], [0, 0.71]], SNOW, { at: [0, 1.44, -0.02], scale: [1.95, 1.25, 1.35], lump: 0.04 });
  clay.worm([[-1.86, 1.5, 0], [-1.45, 1.86, 0], [0, 2.34, 0], [1.45, 1.86, 0], [1.86, 1.5, 0]], [0.06], DARK_WOOD);
  clay.block([0.5, 0.62, 1.0], [0.74, 1.2, 0.1], 0.05, DARK_WOOD);
  clay.block([0.5, 0.6, 1.04], [0.58, 1.06, 0.1], 0.04, GOLD);
  clay.ball([0.69, 0.6, 1.12], 0.04, DARK_WOOD);
  glow.ball([-0.55, 0.86, 0.98], [0.3, 0.3, 0.04], LAMPLIGHT);
  clay.ring([-0.55, 0.86, 1.01], 0.31, 0.06, CREAM);
  clay.block([-0.55, 0.86, 1.03], [0.04, 0.58, 0.04], 0.015, CREAM);
  clay.block([-0.55, 0.86, 1.03], [0.58, 0.04, 0.04], 0.015, CREAM);
  clay.worm([[-1.0, 1.9, -0.3], [-1.02, 2.5, -0.3], [-0.92, 2.78, -0.3]], [0.13, 0.12, 0.13], STONE);
  clay.ring([-0.9, 2.84, -0.3], 0.1, 0.055, 0x747b8a, { rot: [Math.PI / 2, 0.2, 0] });
  clay.ring([1.3, 0.72, 0.99], 0.2, 0.065, RED);
  for (let band = 0; band < 4; band++) {
    const angle = band * Math.PI / 2 + 0.4;
    clay.ball([1.3 + Math.cos(angle) * 0.2, 0.72 + Math.sin(angle) * 0.2, 1.0], [0.075, 0.075, 0.075], CREAM);
  }
  snow.ball([0, 0, 0.3], [1.75, 0.18, 1.35], SNOW, { lump: 0.04 });
}

const FLAGS = [
  (clay, z) => { clay.block([0, 0, 0], [0.56, 0.42, 0.03], 0.012, 0xf7cf3c); clay.block([0, 0, z], [0.1, 0.42, 0.02], 0.008, 0x23406e); clay.block([0, 0, z], [0.56, 0.1, 0.02], 0.008, 0x23406e); },
  (clay, z) => { clay.block([0, 0, 0], [0.56, 0.42, 0.03], 0.012, RED); clay.ball([0, 0, z], [0.13, 0.13, 0.015], 0xffffff); },
  (clay, z) => { clay.block([0, 0, 0], [0.56, 0.42, 0.03], 0.012, 0xffffff); clay.turned([[0, -0.19], [0.26, -0.19], [0.13, 0], [0, 0.18]], 0x2f8f4e, { at: [0, 0, z], scale: [1, 1, 0.05] }); },
  (clay, z) => { clay.block([0, 0, 0], [0.56, 0.42, 0.03], 0.012, 0xffffff); for (const y of [-0.16, 0, 0.16]) clay.block([0, y, z], [0.56, 0.085, 0.02], 0.008, RED); },
];

/** A tall mast with two strings of signal flags. */
function flagMast({ clay, snow, glow }) {
  clay.turned([[0, 0], [0.34, 0], [0.32, 0.16], [0.14, 0.24], [0, 0.25]], STONE);
  clay.worm([[0, 0.1, 0], [0, 3.6, 0]], [0.09, 0.055], CREAM);
  clay.worm([[-0.95, 2.95, 0], [0.95, 2.95, 0]], [0.045], DARK_WOOD);
  glow.ball([0, 3.68, 0], 0.09, LAMPLIGHT);
  for (const side of [1, -1]) {
    clay.worm([[side * 0.9, 2.95, 0.02], [side * 0.66, 1.6, 0.05], [side * 0.12, 0.6, 0.1]], [0.014], 0xc8a676, { lump: 0 });
    for (let flag = 0; flag < 3; flag++) {
      const t = 0.14 + flag * 0.27;
      clay.placed([side * (0.9 - t * 0.42), 2.88 - t * 1.75, 0.05], side * 0.12, 1, inner => FLAGS[(flag + (side > 0 ? 0 : 2)) % 4](inner, 0.022));
    }
  }
  snow.ball([0, 0, 0], [0.5, 0.15, 0.46], SNOW);
}

function crate(clay, at, size, turn) {
  clay.placed(at, turn, 1, inner => {
    inner.block([0, size / 2, 0], [size, size, size], 0.04, WOOD);
    for (const height of [0.12, 0.5, 0.88]) {
      inner.block([0, size * height, size / 2], [size * 1.03, size * 0.2, 0.05], 0.02, PALE_WOOD);
    }
    for (const side of [1, -1]) {
      inner.block([side * size * 0.44, size / 2, size / 2 + 0.03], [size * 0.13, size, 0.05], 0.02, DARK_WOOD);
    }
  });
}

function fish(clay, at, turn, colour) {
  clay.placed(at, turn, 1, inner => {
    inner.ball([0, 0, 0], [0.19, 0.065, 0.085], colour);
    inner.turned([[0, 0], [0.09, 0.0], [0.03, 0.11], [0, 0.12]], colour, { at: [-0.27, 0, 0], rot: [0, 0, -Math.PI / 2], scale: [0.4, 1, 1] });
    inner.ball([0.12, 0.045, 0.05], 0.018, 0x2b1712);
  });
}

function fishCrates({ clay, snow }) {
  crate(clay, [-0.35, 0, 0], 0.66, 0.1);
  crate(clay, [0.4, 0, 0.1], 0.56, -0.25);
  crate(clay, [-0.2, 0.66, -0.04], 0.5, 0.35);
  for (const [x, z, turn, colour] of [[0.32, 0.06, 0.4, 0x7fa9c9], [0.5, 0.2, -0.5, 0x9bbbd0], [0.4, -0.05, 2.6, 0xf0a07a]]) {
    fish(clay, [x, 0.62, z], turn, colour);
  }
  snow.ball([-0.2, 1.17, -0.04], [0.24, 0.07, 0.23], SNOW);
  snow.ball([0, 0, 0.1], [0.9, 0.12, 0.6], SNOW);
}

/** Peeping out from behind the crates. */
function secretParcel({ clay }) {
  clay.block([0, 0.2, 0], [0.42, 0.38, 0.36], 0.05, 0x8d55b5);
  clay.block([0, 0.2, 0], [0.09, 0.4, 0.38], 0.02, GOLD);
  clay.block([0, 0.2, 0], [0.44, 0.4, 0.08], 0.02, GOLD);
  for (const side of [1, -1]) {
    clay.ball([side * 0.08, 0.43, 0], [0.09, 0.05, 0.05], GOLD, { rot: [0, 0, side * 0.45] });
  }
}

function rowingBoat({ clay, snow }) {
  for (let row = 0; row < 4; row++) {
    const y = 0.16 + row * 0.13;
    const wide = 0.42 + row * 0.07;
    const long = 1.0 + row * 0.07;
    clay.ring([0, y, 0], 1, 0.085, row === 3 ? CREAM : row % 2 ? 0x2d8c86 : TEAL, { rot: [Math.PI / 2, 0, 0], scale: [long, wide, 1] });
  }
  clay.ball([0, 0.16, 0], [0.98, 0.12, 0.44], DARK_WOOD);
  for (const x of [-0.4, 0.35]) {
    clay.block([x, 0.48, 0], [0.2, 0.07, 1.0], 0.03, PALE_WOOD);
  }
  clay.worm([[-0.9, 0.62, 0.5], [0.1, 0.62, 0.32], [0.95, 0.6, 0.12]], [0.035], PALE_WOOD);
  clay.ball([1.12, 0.59, 0.08], [0.24, 0.035, 0.1], PALE_WOOD, { rot: [0, 0.18, 0] });
  snow.ball([-0.05, 0.35, -0.1], [0.62, 0.14, 0.3], SNOW, { lump: 0.03 });
  snow.ball([0, 0, 0], [1.4, 0.14, 0.8], SNOW, { lump: 0.03 });
}

function lighthouse({ clay, snow, glow }) {
  for (let rock = 0; rock < 9; rock++) {
    const angle = (rock / 9) * Math.PI * 2;
    const size = 0.42 + Math.sin(rock * 2.7) * 0.12;
    clay.ball([Math.cos(angle) * 1.0, 0.12, Math.sin(angle) * 1.0], [size * 1.1, size * 0.8, size], STONE, { lump: 0.04 });
    snow.ball([Math.cos(angle) * 1.0, 0.12 + size * 0.62, Math.sin(angle) * 1.0], [size * 0.75, size * 0.3, size * 0.68], SNOW, { lump: 0.03 });
  }
  const bands = 6;
  const radius = height => 0.86 - height * 0.085;
  for (let band = 0; band < bands; band++) {
    const low = 0.25 + band * 0.6;
    clay.turned([[0, low], [radius(low), low], [radius(low) - 0.02, low + 0.3], [radius(low + 0.6), low + 0.6], [0, low + 0.6]], band % 2 ? CREAM : RED);
  }
  clay.block([0, 0.78, 0.8], [0.5, 0.85, 0.12], 0.06, DARK_WOOD, { rot: [-0.08, 0, 0] });
  for (const y of [1.95, 3.05]) {
    glow.ball([0, y, radius(y) + 0.03], [0.13, 0.16, 0.05], LAMPLIGHT);
    clay.ring([0, y, radius(y) + 0.05], 0.15, 0.04, DARK_WOOD, { rot: [-0.08, 0, 0] });
  }
  clay.turned([[0, 0], [0.8, 0], [0.82, 0.08], [0.78, 0.13], [0, 0.13]], NIGHT, { at: [0, 3.82, 0] });
  for (let post = 0; post < 10; post++) {
    const angle = (post / 10) * Math.PI * 2;
    clay.worm([[Math.cos(angle) * 0.74, 3.9, Math.sin(angle) * 0.74], [Math.cos(angle) * 0.74, 4.22, Math.sin(angle) * 0.74]], [0.022], NIGHT);
  }
  clay.ring([0, 4.22, 0], 0.74, 0.026, NIGHT, { rot: [Math.PI / 2, 0, 0] });
  glow.turned([[0, 0], [0.36, 0], [0.38, 0.3], [0.36, 0.6], [0, 0.6]], LAMPLIGHT, { at: [0, 3.94, 0] });
  clay.turned([[0, 0], [0.56, 0], [0.5, 0.12], [0.2, 0.42], [0, 0.5]], RED, { at: [0, 4.54, 0] });
  snow.turned([[0.4, 0.2], [0.22, 0.44], [0, 0.56]], SNOW, { at: [0, 4.55, 0], lump: 0.03 });
  clay.ball([0, 5.12, 0], 0.075, GOLD);
  pebble(clay);
}

/** Cousin Pebble, keeping watch from the balcony. */
function pebble(clay) {
  clay.placed([0.28, 3.95, 0.6], 0.25, 1, inner => {
    inner.ball([0, 0.2, 0], [0.17, 0.22, 0.15], 0x33456e);
    inner.ball([0, 0.18, 0.045], [0.13, 0.18, 0.12], CREAM);
    inner.ball([0, 0.47, 0], [0.145, 0.135, 0.135], 0x33456e);
    inner.ball([0, 0.45, 0.04], [0.11, 0.1, 0.105], CREAM);
    inner.turned([[0, 0], [0.036, 0], [0, 0.08]], 0xf08a2c, { at: [0, 0.44, 0.13], rot: [Math.PI / 2, 0, 0] });
    for (const side of [1, -1]) inner.ball([side * 0.05, 0.485, 0.135], 0.02, 0x2b1712, { lump: 0 });
    inner.ring([0, 0.34, 0], 0.11, 0.035, RED, { rot: [Math.PI / 2, 0, 0] });
  });
}

/** Jagged peaks frozen together, their tops white with snow. */
function iceberg({ clay, snow, ice }, random) {
  for (const [x, z, wide, tall] of [[0, -0.05, 0.66, 1.55], [-0.6, 0.14, 0.46, 0.95], [0.56, 0.08, 0.44, 1.1], [0.14, 0.5, 0.36, 0.55]]) {
    const place = { at: [x, -0.05, z], rot: [(random() - 0.5) * 0.2, random() * 3, (random() - 0.5) * 0.24], scale: [1, 1, 0.8], lump: 0.05 };
    clay.turned([[0, 0], [wide, 0], [wide * 0.86, tall * 0.2], [wide * 0.62, tall * 0.55], [wide * 0.34, tall * 0.82], [0, tall]], BERG, place);
    snow.turned([[wide * 0.6, tall * 0.62], [wide * 0.47, tall * 0.76], [wide * 0.36, tall * 0.88], [0, tall * 1.07]], SNOW, place);
    for (const side of [1, -1]) {
      ice.worm([[x + side * wide * 0.2, tall * 0.55, z + wide * 0.52], [x + side * wide * 0.34, tall * 0.3, z + wide * 0.64], [x + side * wide * 0.28, 0.05, z + wide * 0.74]], [0.01, 0.035, 0.012], 0x8fd0ee, { lump: 0 });
    }
  }
  snow.ball([0, 0.0, 0.1], [1.12, 0.12, 0.84], SNOW, { lump: 0.04 });
}

function igloo({ clay, snow, glow }) {
  const rows = 5;
  for (let row = 0; row < rows; row++) {
    const up = (row / rows) * Math.PI / 2;
    const ring = Math.cos(up) * 1.18;
    const count = Math.max(5, Math.round(ring * 11));
    for (let block = 0; block < count; block++) {
      const angle = ((block + (row % 2) * 0.5) / count) * Math.PI * 2;
      const isDoor = row < 3 && Math.cos(angle - Math.PI / 2) > 0.9;
      if (!isDoor) {
        clay.block([Math.cos(angle) * ring, 0.16 + Math.sin(up) * 1.12, Math.sin(angle) * ring], [(ring * 6.1) / count, 0.34, 0.22], 0.075, (row + block) % 3 ? 0xe9f4fb : 0xd8eaf6, { rot: [0, Math.PI / 2 - angle, 0] });
      }
    }
  }
  snow.ball([0, 1.2, 0], [0.55, 0.16, 0.55], SNOW);
  for (const z of [1.15, 1.42]) {
    clay.ring([0, 0.32, z], 0.44, 0.12, 0xe9f4fb);
  }
  glow.ball([0, 0.3, 1.02], [0.36, 0.38, 0.05], 0xffb45e);
  snow.ball([0, -0.02, 0], [1.55, 0.14, 1.6], SNOW, { lump: 0.03 });
}

function fishingHole({ clay, snow, ice }) {
  for (let lump = 0; lump < 12; lump++) {
    const angle = (lump / 12) * Math.PI * 2;
    snow.ball([Math.cos(angle) * 0.44, 0.02, Math.sin(angle) * 0.38], [0.15, 0.09, 0.13], SNOW);
  }
  ice.ball([0, 0.0, 0], [0.4, 0.03, 0.34], 0x1f4f7d, { lump: 0 });
  clay.block([-0.75, 0.2, 0.15], [0.4, 0.1, 0.36], 0.04, PALE_WOOD);
  for (const [x, z] of [[-0.9, 0.02], [-0.6, 0.02], [-0.9, 0.28], [-0.6, 0.28]]) {
    clay.worm([[x, 0, z], [x, 0.18, z]], [0.03], DARK_WOOD);
  }
  clay.worm([[-0.55, 0.12, -0.1], [-0.2, 0.75, -0.05], [0.02, 1.0, 0]], [0.03, 0.02, 0.012], WOOD);
  clay.worm([[0.02, 1.0, 0], [0.03, 0.05, 0]], [0.007], CREAM, { lump: 0 });
  clay.ball([0.03, 0.09, 0], 0.045, RED);
  clay.turned([[0, 0], [0.13, 0], [0.17, 0.24], [0.15, 0.24], [0, 0.1]], TEAL, { at: [-0.72, 0, 0.62] });
  fish(clay, [-0.7, 0.24, 0.62], 0.7, 0x9bbbd0);
}

/** A slip of paper frozen just under the surface. */
function receipt({ clay, ice }) {
  clay.block([0, 0.015, 0], [0.34, 0.02, 0.5], 0.008, CREAM, { lump: 0 });
  for (let line = 0; line < 4; line++) {
    clay.block([-0.02 * (line % 2), 0.03, -0.17 + line * 0.1], [0.24 - (line % 2) * 0.05, 0.008, 0.024], 0.003, 0x4a5a86, { lump: 0 });
  }
  clay.ball([0.08, 0.03, 0.2], [0.05, 0.006, 0.05], RED, { lump: 0 });
  ice.ring([0, 0.0, 0], 0.42, 0.02, FROST, { rot: [Math.PI / 2, 0, 0], scale: [0.8, 1, 1], lump: 0 });
}

/** Two grooves running away from the camera once the prop is turned, edged with scraped-up snow. */
function sledgeTracks({ clay, snow }) {
  for (const side of [1, -1]) {
    clay.worm([[side * 0.32, 0.0, 3.4], [side * 0.36, 0.0, 1.2], [side * 0.3, 0.0, -1.2], [side * 0.34, 0.0, -5]], [0.055], 0x5c86ab, { scale: [1, 0.3, 1], lump: 0 });
    for (let scrape = 0; scrape < 14; scrape++) {
      const size = 0.07 + Math.sin(scrape * 2.1 + side) * 0.025;
      snow.ball([side * (0.47 + Math.sin(scrape * 1.3) * 0.03), 0.01, 3.2 - scrape * 0.58], [size, size * 0.6, size * 1.9], SNOW);
    }
  }
}

function ribbon({ clay }) {
  clay.worm([[-0.5, 0.27, 0.05], [-0.24, 0.27, -0.13], [0.02, 0.27, 0.08], [0.27, 0.27, -0.1], [0.52, 0.27, 0.08]], [0.075], RED, { scale: [1, 0.4, 1] });
  clay.ball([-0.52, 0.115, 0.06], [0.1, 0.03, 0.08], CREAM);
}
