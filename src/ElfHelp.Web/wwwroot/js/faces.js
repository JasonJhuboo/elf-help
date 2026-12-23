// Faces shared by the whole cast: glossy bead eyes, brows, and a set of swappable clay mouths, posed by mood.

const LIP = 0x8c2f2a;
const TONGUE = 0xe8716a;
const EYE = 0x2b1712;

/** Brow lift and tilt (positive tilt raises the inner ends: kind or worried), eye opening and mouth for each mood. */
const MOODS = {
  Neutral: { lift: 0, tilt: 0, eyes: 1, mouth: 'resting' },
  Happy: { lift: 0.35, tilt: 0.1, eyes: 0.92, mouth: 'grin' },
  Surprised: { lift: 1, tilt: 0.05, eyes: 1.22, mouth: 'round' },
  Worried: { lift: 0.3, tilt: 0.45, eyes: 1.05, mouth: 'wobble' },
  Thinking: { lift: 0.2, tilt: -0.15, eyes: 0.8, mouth: 'sideways', cocked: 0.8 },
  Sleepy: { lift: -0.2, tilt: 0.12, eyes: 0.12, mouth: 'round', drowsy: true },
};

export const MOOD_NAMES = Object.keys(MOODS);

/** The front of a ball at (x, y), for laying features on a cheek or muzzle. */
export const onBall = ([cx, cy, cz], [rx, ry, rz]) => (x, y) => cz + rz * Math.sqrt(Math.max(0.02, 1 - ((x - cx) / rx) ** 2 - ((y - cy) / ry) ** 2));

export function addEye(clay, [x, y, z], size, turn, colour = EYE) {
  const outward = [Math.sin(turn), 0, Math.cos(turn)];
  const side = [Math.cos(turn), 0, -Math.sin(turn)];
  clay.ball([x, y, z], [size, size * 1.28, size * 0.62], colour, { rot: [0, turn, 0], lump: 0 });
  const sparkle = (across, up, radius) => clay.ball(
    [x + side[0] * across + outward[0] * size * 0.5, y + up, z + side[2] * across + outward[2] * size * 0.5], radius, 0xffffff, { lump: 0 });
  sparkle(size * 0.3, size * 0.5, size * 0.27);
  sparkle(-size * 0.28, -size * 0.42, size * 0.13);
}

const curve = (at, width, surface, bend) => [-1, -0.5, 0, 0.5, 1].map(place => {
  const x = at[0] + place * width;
  const y = at[1] + bend(place) * width;
  return [x, y, surface(x, y) + 0.004];
});

const MOUTHS = {
  smile: (clay, at, width, surface) => clay.worm(curve(at, width, surface, place => place * place * 0.5 - 0.2), [width * 0.09, width * 0.13, width * 0.14, width * 0.13, width * 0.09], LIP, { lump: 0 }),
  /** An open laugh: a wide upturned lip with the mouth hanging below its middle. */
  grin: (clay, at, width, surface) => {
    const [x, y] = at;
    const low = y - width * 0.3;
    clay.ball([x, low, surface(x, low)], [width * 0.68, width * 0.4, width * 0.16], LIP, { lump: 0 });
    clay.ball([x, low - width * 0.17, surface(x, low - width * 0.17) + width * 0.08], [width * 0.4, width * 0.17, width * 0.12], TONGUE, { lump: 0 });
    clay.worm(curve(at, width * 1.15, surface, place => place * place * 0.55 - 0.18), [width * 0.08, width * 0.13, width * 0.14, width * 0.13, width * 0.08], LIP, { lump: 0 });
  },
  round: (clay, at, width, surface) => clay.ball([at[0], at[1], surface(at[0], at[1])], [width * 0.42, width * 0.52, width * 0.24], LIP, { lump: 0 }),
  wobble: (clay, at, width, surface) => clay.worm(curve(at, width * 0.85, surface, place => 0.12 - place * place * 0.42 + Math.sin(place * 6) * 0.06), [width * 0.09, width * 0.13, width * 0.13, width * 0.13, width * 0.09], LIP, { lump: 0 }),
  sideways: (clay, at, width, surface) => clay.worm(curve([at[0] + width * 0.25, at[1], 0], width * 0.6, surface, place => place * 0.22), [width * 0.1, width * 0.13, width * 0.1], LIP, { lump: 0 }),
};

/**
 * Gives a puppet its eyes, brows and mouths. All places are on the head part.
 * @param {import('./puppet.js').Puppet} puppet
 * @param {object} face
 * @param {{ x: number, y: number, z: number, size: number, turn: number }} face.eyes
 * @param {{ y: number, z: number, width: number, colour: number, thick?: number }} face.brows
 * @param {{ at: number[], width: number, surface: (x: number, y: number) => number, resting?: string | ((clay: object) => void) }} face.mouth
 * @param {(clay: object) => void} [face.gloss] other shiny things on the face, such as a nose
 */
export function addFace(puppet, { eyes, brows, mouth, gloss }) {
  const { shiny } = puppet.palette;
  puppet.part('eyes', [0, eyes.y, 0], clay => {
    for (const side of [1, -1]) {
      addEye(clay, [side * eyes.x, 0, eyes.z], eyes.size, side * eyes.turn);
    }
  }, { parent: 'head', material: shiny });
  if (gloss) {
    puppet.part('gloss', [0, 0, 0], gloss, { parent: 'head', material: shiny });
  }
  const thick = brows.thick ?? brows.width * 0.27;
  for (const [name, side] of [['browLeft', 1], ['browRight', -1]]) {
    puppet.part(name, [side * eyes.x * 1.1, brows.y, brows.z], clay => {
      clay.worm([[-side * brows.width, -thick * 0.2, thick * 0.6], [0, thick * 0.5, 0], [side * brows.width, -thick * 1.2, -brows.width * 0.55]], [thick * 0.8, thick, thick * 0.6], brows.colour, { lump: 0 });
    }, { parent: 'head' });
  }
  const shapes = { ...MOUTHS, resting: resting(mouth) };
  puppet.mouths = Object.fromEntries(Object.entries(shapes).map(([name, model]) => [name,
    puppet.part(`mouth-${name}`, [0, 0, 0], clay => model(clay, mouth.at, mouth.width, mouth.surface), { parent: 'head' })]));
  puppet.face = { browHeight: brows.y, browSize: brows.width };
  setMood(puppet, 'Neutral');
}

const resting = mouth => (typeof mouth.resting === 'function' ? mouth.resting : MOUTHS[mouth.resting ?? 'smile']);

export function setMood(puppet, name) {
  const mood = MOODS[name] ?? MOODS.Neutral;
  puppet.eyeOpening = mood.eyes;
  puppet.drowsy = Boolean(mood.drowsy);
  for (const [shape, mesh] of Object.entries(puppet.mouths)) {
    mesh.visible = shape === mood.mouth;
  }
  for (const [part, side] of [['browLeft', 1], ['browRight', -1]]) {
    const cocked = side > 0 ? mood.cocked ?? 0 : 0;
    puppet.parts[part].position.y = puppet.face.browHeight + (mood.lift + cocked) * puppet.face.browSize * 0.7;
    puppet.parts[part].rotation.z = -side * mood.tilt;
  }
}
