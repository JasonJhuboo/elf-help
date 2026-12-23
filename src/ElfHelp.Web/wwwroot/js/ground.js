// The snow itself: one smooth sheet for each outdoor area, gently rolling in the clearing and rising into drifts under
// the forest, with trodden paths and hollows for water.
import * as THREE from '../lib/three.module.min.js';

const SIZE = 64;
/** Beyond the clearing the snow rises into drifts, or falls away where drift is below zero. */
/** Rivers and ponds are hollows: an ellipse at (x, z). */
const LANDS = {
  square: {
    clearing: 11,
    paths: [
      { from: [-1.2, -3], to: [-0.7, 1.4], width: 0.75 },
      { from: [-0.9, -0.6], to: [2.9, -1.4], width: 0.6 },
      { from: [-0.7, 1.2], to: [1.9, 12], width: 0.7 },
      { from: [-0.8, 0.8], to: [-4.2, 2.8], width: 0.5 },
      { from: [-0.4, 3.4], to: [-6.2, 12], width: 0.6 },
    ],
    hollows: [{ x: -5.2, z: 3.6, across: 2, deep: 1.6, depth: 0.1 }],
  },
  garden: {
    clearing: 10,
    paths: [
      { from: [0.4, -2.6], to: [-0.3, 2.9], width: 0.7 },
      { from: [-0.3, 2.9], to: [-2.2, 12], width: 0.75 },
      { from: [0.1, 0.4], to: [12, 3.8], width: 0.6 },
      { from: [-0.4, 3.4], to: [-5, 2.9], width: 0.45 },
    ],
    hollows: [{ x: -6.1, z: 2.9, across: 0.75, deep: 4.6, depth: 0.42 }],
  },
  harbour: {
    clearing: 10,
    paths: [
      { from: [-12, 4.8], to: [-3, 3.2], width: 0.7 },
      { from: [-3, 3.2], to: [1, -1.2], width: 0.75 },
      { from: [-2.4, 2.6], to: [-4.2, 1.2], width: 0.5 },
      { from: [0.6, 0.6], to: [3.4, 0.4], width: 0.5 },
    ],
    hollows: [],
    sea: { from: -2, to: -19, depth: 0.75 },
    /** The jetty's deck, then the ice beyond the shore. */
    floor: (x, z) => (Math.abs(x - 1) < 1.05 && z < -0.9 && z > -5.3 ? 0.12 : z < -2.6 ? -0.32 : null),
  },
  forest: {
    clearing: 9.5,
    paths: [
      { from: [9, 10], to: [2.4, 3], width: 0.7 },
      { from: [2.4, 3], to: [0.4, -1.2], width: 0.7 },
      { from: [0.8, -1.4], to: [2.2, -12], width: 0.6 },
      { from: [1.4, 1.4], to: [-13, -0.9], width: 0.7 },
    ],
    hollows: [],
  },
  grove: {
    clearing: 7.2,
    paths: [{ from: [0, 11], to: [0, -0.4], width: 0.75 }],
    hollows: [],
  },
  ridge: {
    clearing: 10,
    paths: [
      { from: [13, 7], to: [3, 2.2], width: 0.7 },
      { from: [3, 2.2], to: [-2.4, -2.6], width: 0.75 },
      { from: [3, 2.2], to: [5, -5], width: 0.6 },
      { from: [0.6, 0.6], to: [-6.4, 3.6], width: 0.5 },
    ],
    hollows: [],
  },
  globes: {
    clearing: 9.5,
    paths: [
      { from: [-7, 4], to: [-1, 1.4], width: 0.7 },
      { from: [-1, 1.4], to: [0, -2.4], width: 0.7 },
      { from: [-0.6, 1], to: [10, -7.9], width: 0.6 },
      { from: [-1, 1.4], to: [-3, 6.6], width: 0.55 },
    ],
    hollows: [],
  },
  'globe-village': {
    clearing: 7.2,
    drift: -1.6,
    paths: [
      { from: [0, 6.6], to: [0, -2.4], width: 0.75 },
      { from: [0, 0.6], to: [-4, 1.2], width: 0.5 },
      { from: [0, 0.6], to: [4, 1.4], width: 0.5 },
    ],
    hollows: [],
  },
  peak: {
    clearing: 7.6,
    drift: -3,
    paths: [
      { from: [-5.2, 6.8], to: [-1, 1.2], width: 0.65 },
      { from: [-1, 1.2], to: [2.6, -1.2], width: 0.6 },
      { from: [-0.4, 1], to: [6, 1.4], width: 0.5 },
    ],
    hollows: [],
  },
  council: {
    clearing: 8.8,
    paths: [
      { from: [0, 12], to: [0, 0], width: 0.75 },
      { from: [-3.6, -0.8], to: [3.6, -0.8], width: 1.1 },
    ],
    hollows: [],
  },
  bay: {
    clearing: 11,
    paths: [],
    hollows: [{ x: 0, z: 0, across: 10.6, deep: 10.6, depth: 0.4 }],
    floor: (x, z) => (Math.abs(x) < 1.05 && z > 7.8 ? 0.12 : Math.hypot(x, z) < 9.8 ? 0 : null),
  },
};
const SNOW = new THREE.Color(0xf4f8ff);
const HOLLOW = new THREE.Color(0xd3e0f2);
const TRODDEN = new THREE.Color(0xe3d3c4);

const smooth = (low, high, value) => THREE.MathUtils.smoothstep(value, low, high);

function pathStrength(paths, x, z) {
  let strongest = 0;
  for (const { from, to, width } of paths) {
    const dx = to[0] - from[0];
    const dz = to[1] - from[1];
    const along = THREE.MathUtils.clamp(((x - from[0]) * dx + (z - from[1]) * dz) / (dx * dx + dz * dz), 0, 1);
    const wander = Math.sin(along * 9 + from[0]) * 0.18;
    const distance = Math.hypot(x - from[0] - dx * along + wander, z - from[1] - dz * along);
    strongest = Math.max(strongest, 1 - smooth(width * 0.55, width * 1.25, distance));
  }
  return strongest;
}

export class Land {
  /** @param {string} areaId */
  constructor(areaId) {
    this.shape = LANDS[areaId];
  }

  /** Where feet go: on a jetty or ice if there is any here, otherwise on the snow. */
  heightAt(x, z) {
    return this.shape.floor?.(x, z) ?? this.snowAt(x, z);
  }

  snowAt(x, z) {
    const { clearing, drift = 1, paths, hollows, sea } = this.shape;
    const roll = Math.sin(x * 0.55 + 1) * Math.cos(z * 0.5) * 0.07;
    const drifts = smooth(clearing, clearing + 7, Math.hypot(x, z)) * (1.3 + Math.sin(x * 0.45) * 0.5 + Math.cos(z * 0.52 + 0.8) * 0.5) * drift;
    const land = hollows.reduce((height, hollow) => {
      const share = 1 - smooth(0.75, 1.15, Math.hypot((x - hollow.x) / hollow.across, (z - hollow.z) / hollow.deep));
      return height * (1 - share) - share * hollow.depth;
    }, roll + drifts - pathStrength(paths, x, z) * 0.07);
    if (!sea) {
      return land;
    }
    const shoreline = sea.from - 0.2 + Math.sin(x * 0.8 + 0.6) * 0.22 + Math.sin(x * 1.9) * 0.08;
    const wet = smooth(-shoreline, 0.7 - shoreline, -z) * (1 - smooth(-sea.to, 4 - sea.to, -z));
    return land * (1 - wet) - sea.depth * wet;
  }

  createMesh({ snow }, detail, shade = 0xffffff) {
    const steps = Math.round(180 * detail);
    const geometry = new THREE.PlaneGeometry(SIZE, SIZE, steps, steps).rotateX(-Math.PI / 2);
    const points = geometry.getAttribute('position');
    const colours = new Float32Array(points.count * 3);
    const colour = new THREE.Color();
    const shadow = new THREE.Color(shade);
    for (let index = 0; index < points.count; index++) {
      const x = points.getX(index);
      const z = points.getZ(index);
      points.setY(index, this.snowAt(x, z));
      const hollow = 0.35 + 0.35 * Math.sin(x * 0.8 + z * 0.3) * Math.cos(z * 0.7);
      colour.copy(SNOW).lerp(HOLLOW, hollow).lerp(TRODDEN, pathStrength(this.shape.paths, x, z) * 0.8).multiply(shadow).toArray(colours, index * 3);
    }
    geometry.setAttribute('color', new THREE.BufferAttribute(colours, 3));
    geometry.computeVertexNormals();
    const ground = new THREE.Mesh(geometry, snow);
    ground.receiveShadow = true;
    return ground;
  }
}
