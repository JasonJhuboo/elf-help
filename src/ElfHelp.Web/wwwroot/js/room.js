// A room cut open like a doll's house: plank floor, a back wall and two sides, and nothing between us and the people.
import * as THREE from '../lib/three.module.min.js';
import { ClayBuilder, seededRandom } from './clay-builder.js';
import { Land } from './ground.js';
import { CREAM, DARK_WOOD, PALE_WOOD, WOOD } from './paint.js';

const WALL_HEIGHT = 3;
const THICK = 0.22;
/** Snow at night, seen from a bright room. */
const OUTSIDE = 0x6f80bd;

/** Wallpaper, panelling and stripes for each room; a cave has rocks instead. */
const ROOMS = {
  workshop: { wall: 0xe6d9b8, stripe: 0xd8c79c, panel: 0x4f8179, floor: [0x9a7358, 0x90694f, 0xa47d62] },
  stables: { wall: 0xb98a5c, stripe: 0xa97b4f, panel: 0x7d4f36, floor: [0xa58a5e, 0x9b7f55, 0xb0956a] },
  tunnels: { rocks: [0x6f6a8a, 0x625d80, 0x7d7898], floor: [0x6a6480, 0x5f5a76, 0x746e8c], outside: 0x23264a },
  'troll-hall': { rocks: [0x7d6a78, 0x6e5d6e, 0x8c7886], floor: [0x75657a, 0x695a70, 0x807086], outside: 0x23264a },
  bakery: { wall: 0xe9b98a, stripe: 0xf3cfa2, panel: 0xb5583f, floor: [0xb08a66, 0xa57f5c, 0xbb9570], outside: 0x23264a },
  cottage: { wall: 0xe3a9b0, stripe: 0xf0cdc9, panel: 0xf3e9da, floor: [0x94705c, 0x8a6653, 0x9e7a66] },
};

export class Room {
  constructor(areaId, width, depth) {
    Object.assign(this, { width, depth, colours: ROOMS[areaId] });
  }

  heightAt() {
    return 0;
  }

  /** The walls cast no shadow, or the light from the front left could not get in. */
  createMesh(palette, detail) {
    const isCave = Boolean(this.colours.rocks);
    const floor = this.model(palette.clay, detail, clay => (isCave ? this.layRock(clay) : this.layFloor(clay)));
    const walls = this.model(palette.snow, detail, clay => {
      const build = (...wall) => (isCave ? this.pileRocks(clay, ...wall) : this.buildWall(clay, ...wall));
      build(this.width, [0, 0, -this.depth / 2 - THICK / 2], 0);
      for (const side of [1, -1]) {
        build(this.depth, [side * (this.width / 2 + THICK / 2), 0, 0], -side * Math.PI / 2);
      }
    });
    walls.castShadow = false;
    return new THREE.Group().add(floor, walls, this.snowOutside(palette, detail));
  }

  /** The house stands in the clearing, with the snow well below its floor. */
  snowOutside(palette, detail) {
    const snow = new Land('square').createMesh(palette, detail * 0.5, this.colours.outside ?? OUTSIDE);
    snow.position.y = -0.55;
    return snow;
  }

  model(material, detail, build) {
    const clay = new ClayBuilder(detail);
    build(clay);
    return clay.mesh(material);
  }

  layFloor(clay) {
    const boards = Math.round(this.width / 0.62);
    const board = this.width / boards;
    const { floor } = this.colours;
    for (let index = 0; index < boards; index++) {
      const x = -this.width / 2 + board * (index + 0.5);
      const joint = ((index * 0.37) % 0.6 - 0.3) * this.depth;
      const back = -this.depth / 2;
      const lengths = [[back, joint], [joint, this.depth / 2]];
      lengths.forEach(([from, to], half) => clay.block([x, -0.07, (from + to) / 2], [board - 0.025, 0.14, to - from - 0.025], 0.035, floor[(index + half) % 3], { lump: 0.006 }));
    }
    clay.block([0, -0.2, 0], [this.width + 0.4, 0.24, this.depth + 0.3], 0.08, DARK_WOOD);
  }

  /** Smooth trodden stone with flat slabs in it. */
  layRock(clay) {
    const random = seededRandom(this.width * 31);
    const { floor } = this.colours;
    clay.block([0, -0.2, 0], [this.width + 0.7, 0.4, this.depth + 0.5], 0.12, floor[0], { lump: 0 });
    for (let slab = 0; slab < 34; slab++) {
      const at = [(random() - 0.5) * (this.width - 1.4), -0.015, (random() - 0.5) * (this.depth - 1.2)];
      clay.ball(at, [0.35 + random() * 0.5, 0.03, 0.28 + random() * 0.35], floor[slab % 3], { rot: [0, random() * 3, 0], lump: 0.008 });
    }
  }

  /** A wall of boulders, bulging a little into the cave and ragged along the top. */
  pileRocks(clay, length, at, turn) {
    const random = seededRandom(length * 17 + turn);
    const { rocks } = this.colours;
    clay.placed(at, turn, 1, inner => {
      inner.block([0, WALL_HEIGHT / 2 - 0.2, -0.15], [length + THICK * 2, WALL_HEIGHT, THICK], 0.08, rocks[1]);
      const across = Math.round(length / 0.85);
      for (let row = 0; row < 4; row++) {
        for (let column = 0; column <= across; column++) {
          const x = ((column + (row % 2) * 0.5) / across - 0.5) * length;
          const size = 0.5 + random() * 0.22;
          inner.ball([x, 0.2 + row * 0.82 + random() * 0.2, -0.12], [size * 1.15, size, 0.3], rocks[Math.floor(random() * 3)], { rot: [0, 0, random()], lump: 0.05 });
        }
      }
    });
  }

  buildWall(clay, length, at, turn) {
    const { wall, stripe, panel } = this.colours;
    clay.placed(at, turn, 1, inner => {
      inner.block([0, WALL_HEIGHT / 2 - 0.15, 0], [length + THICK * 2, WALL_HEIGHT + 0.3, THICK], 0.05, wall);
      const stripes = Math.round(length / 0.75);
      for (let index = 0; index < stripes; index++) {
        inner.block([((index + 0.5) / stripes - 0.5) * length, 1.9, THICK / 2], [0.3, 1.95, 0.02], 0.008, stripe, { lump: 0.003 });
      }
      const panels = Math.round(length / 0.5);
      for (let index = 0; index < panels; index++) {
        inner.block([((index + 0.5) / panels - 0.5) * length, 0.38, THICK / 2 + 0.02], [length / panels - 0.03, 0.94, 0.07], 0.025, panel);
      }
      inner.block([0, 0.89, THICK / 2 + 0.03], [length, 0.1, 0.13], 0.04, panel === CREAM ? PALE_WOOD : WOOD);
      inner.block([0, WALL_HEIGHT, 0], [length + THICK * 2, 0.2, THICK + 0.16], 0.07, DARK_WOOD);
    });
  }
}
