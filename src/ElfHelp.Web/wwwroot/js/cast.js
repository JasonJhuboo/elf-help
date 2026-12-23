// Everyone in the story by name.
import { createHoot, createWaddles } from './birds.js';
import { createBramble } from './bramble.js';
import { createMrsClaus, createSanta } from './clauses.js';
import { createFlurry } from './flurry.js';
import { createJuniper, createThistle } from './juniper.js';
import { createPip } from './pip.js';
import { createTansy } from './tansy.js';
import { createGrub, createNub } from './trolls.js';

export const CAST = {
  Pip: createPip,
  Bramble: createBramble,
  Santa: createSanta,
  'Mrs Claus': createMrsClaus,
  Waddles: createWaddles,
  Tansy: createTansy,
  Juniper: createJuniper,
  Thistle: createThistle,
  Grub: createGrub,
  Nub: createNub,
  Hoot: createHoot,
  Flurry: createFlurry,
};
