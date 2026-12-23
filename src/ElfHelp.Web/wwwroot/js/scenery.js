// Gathers an area's props into a few meshes (clay, snow, glowing, ice and glass) so it stays cheap on phones.
import { ClayBuilder, seededRandom } from './clay-builder.js';
import { GARDEN } from './scenery-cottage.js';
import { COUNCIL } from './scenery-council.js';
import { FOREST } from './scenery-forest.js';
import { GLOBES } from './scenery-globes.js';
import { HARBOUR } from './scenery-harbour.js';
import { INDOOR } from './scenery-indoor.js';
import { OUTDOOR } from './scenery-outdoor.js';
import { PEAK } from './scenery-peak.js';
import { RIDGE } from './scenery-ridge.js';
import { TUNNELS } from './scenery-tunnels.js';

/** @typedef {{ clay: ClayBuilder, snow: ClayBuilder, glow: ClayBuilder, ice: ClayBuilder, glass: ClayBuilder }} Kit */
/** @typedef {(kit: Kit, random: () => number, rise: (x: number, z: number) => number) => void} Builder */

const BUILDERS = { ...OUTDOOR, ...INDOOR, ...GARDEN, ...HARBOUR, ...FOREST, ...RIDGE, ...TUNNELS, ...GLOBES, ...PEAK, ...COUNCIL };

/** Where props shed light, as offsets from the prop. */
export const LIGHT_POINTS = {
  Workshop: [[0, 1.6, 2.9]],
  Lamp: [[0, 2.3, 0.55]],
  BakeryStall: [[0, 1.6, 0.9]],
  ToyMachine: [[0.3, 1.5, 2.1]],
  Fireplace: [[0, 0.9, 1.3]],
  ChristmasTree: [[-0.4, 1.7, 1.5]],
  Cottage: [[0, 1.4, 3.0]],
  Bridge: [[0.7, 1.8, 0.6]],
  Dresser: [[0, 2.1, 1.3]],
  HarbourHut: [[-0.4, 1.1, 1.8]],
  Jetty: [[-0.6, 1.4, -3.1]],
  Lighthouse: [[0, 3.6, 1.6]],
  Igloo: [[0, 0.6, 1.8]],
  LightCrystal: [[0, 1.5, 1.2]],
  ToadstoolHouse: [[0, 1.0, 1.7]],
  Moonbells: [[0, 1.2, 1.3]],
  StableBlock: [[0, 1.5, 2.6]],
  MuddledStalls: [[-2.4, 2.0, 1.4], [2.4, 2.0, 1.4]],
  Stalls: [[-2.4, 2.0, 1.4], [2.4, 2.0, 1.4]],
  TrollDoor: [[1.4, 1.7, 0.9]],
  TrollDoorOpen: [[1.4, 1.7, 0.9]],
  WallTorch: [[0, 2.0, 0.9]],
  TrollTable: [[0, 1.4, 0.3]],
  GreatGlobe: [[0, 2.4, 2.6]],
  PolishingCart: [[0.5, 1.4, 0.9]],
  MemoryTower: [[0, 1.8, 2.3]],
  TinyHouse: [[0, 1.1, 1.5]],
  Observatory: [[0, 1.2, 2.5]],
  BrightWindow: [[0, 1.7, 1.3]],
  CouncilFire: [[0, 1.5, 0.7]],
  GreatOven: [[0, 1.0, 2.6]],
  MixingTable: [[-0.4, 2.0, 0.6]],
  Sleigh: [[0, 1.9, 1.7]],
};

/** Where chimneys smoke. The cottage fire has gone out. */
export const CHIMNEYS = { Workshop: [1.35, 4.15, -0.3], HarbourHut: [-0.9, 2.95, -0.3] };

/**
 * @param {{ room: object | null, props: { kind: string, x: number, z: number, turnDegrees: number, scale: number }[] }} area
 * @param {import('./clay-material.js').ClayPalette} palette
 * @param {number} detail
 * @param {(x: number, z: number) => number} heightAt
 */
export function createScenery({ room, props }, palette, detail, heightAt) {
  const kit = { clay: new ClayBuilder(detail), snow: new ClayBuilder(detail), glow: new ClayBuilder(detail), ice: new ClayBuilder(detail), glass: new ClayBuilder(detail) };
  props.forEach((prop, index) => {
    const build = BUILDERS[prop.kind];
    if (build) {
      placeAll(kit, [prop.x, heightAt(prop.x, prop.z), prop.z], prop, () => build(kit, seededRandom(index + 7), riseAround(prop, heightAt)));
    }
  });
  const used = Object.entries(kit).filter(([, builder]) => builder.positions.length > 0).filter(([name]) => !(room && name === 'snow'));
  return used.map(([name, builder]) => {
    const mesh = builder.mesh(palette[name]);
    mesh.castShadow = name === 'clay' || name === 'snow';
    return mesh;
  });
}

/** How much higher the ground is at a place beside the prop than under it, for things that lie along the snow. */
function riseAround(prop, heightAt) {
  const turn = (prop.turnDegrees * Math.PI) / 180;
  const base = heightAt(prop.x, prop.z);
  return (x, z) => heightAt(prop.x + x * Math.cos(turn) + z * Math.sin(turn), prop.z - x * Math.sin(turn) + z * Math.cos(turn)) - base;
}

function placeAll(kit, at, prop, build) {
  const turn = (prop.turnDegrees * Math.PI) / 180;
  const nest = Object.values(kit).reduce((inner, builder) => () => builder.placed(at, turn, prop.scale, inner), build);
  nest();
}
