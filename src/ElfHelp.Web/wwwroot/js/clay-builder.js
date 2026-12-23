// Shapes for modelling in clay: rounded balls, tapered worms, soft boxes and turned profiles, all gathered into one
// painted mesh so a whole character part or forest is a single draw. Every surface gets slight lumps, as if hand rolled.
import * as THREE from '../lib/three.module.min.js';

const position = new THREE.Vector3();
const normal = new THREE.Vector3();
const paint = new THREE.Color();
const UP = new THREE.Vector3(0, 1, 0);

/** Repeatable pseudo-random numbers (mulberry32, from the Stormcrag RPG's geometry kit). */
export function seededRandom(seed) {
  let a = seed >>> 0;
  return () => {
    a = (a + 0x6d2b79f5) >>> 0;
    let t = a;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

/** Smooth lumpiness from -1 to 1 at a point. */
function lumps(x, y, z) {
  return (Math.sin(x * 7.1 + y * 3.3) + Math.sin(y * 8.3 - z * 4.1 + 1.7) + Math.sin(z * 7.7 + x * 2.9 + 4.2)) / 3;
}

/** Puts +y along a direction. */
function pointing(direction) {
  return new THREE.Quaternion().setFromUnitVectors(UP, direction.clone().normalize());
}

/** Squares along each side of a box, and how many of them at either end make the rounded edge. */
const FINE_BOX = { steps: 10, edge: 3 };
const COARSE_BOX = { steps: 6, edge: 2 };

export class ClayBuilder {
  /** @param {number} detail 1 is fully rounded; phones use less */
  constructor(detail = 1) {
    this.detail = detail;
    this.positions = [];
    this.normals = [];
    this.colours = [];
    this.indices = [];
    this.frame = new THREE.Matrix4();
  }

  /** Everything added inside `model` is placed by this position, turn and size. */
  placed(at, turn, scale, model) {
    const outer = this.frame;
    const local = new THREE.Matrix4().compose(new THREE.Vector3(...at), new THREE.Quaternion().setFromAxisAngle(UP, turn), new THREE.Vector3(scale, scale, scale));
    this.frame = outer.clone().multiply(local);
    model(this);
    this.frame = outer;
  }

  segments(count) {
    return Math.max(6, Math.round(count * this.detail));
  }

  /**
   * @param {THREE.BufferGeometry} geometry
   * @param {number} colour
   * @param {{ at?: number[], rot?: number[], quaternion?: THREE.Quaternion, scale?: number[], lump?: number }} [place]
   */
  add(geometry, colour, { at = [0, 0, 0], rot = [0, 0, 0], quaternion, scale = [1, 1, 1], lump = 0.012 } = {}) {
    const turn = quaternion ?? new THREE.Quaternion().setFromEuler(new THREE.Euler(...rot));
    const matrix = new THREE.Matrix4().compose(new THREE.Vector3(...at), turn, new THREE.Vector3(...scale)).premultiply(this.frame);
    const normalMatrix = new THREE.Matrix3().getNormalMatrix(matrix);
    const points = geometry.getAttribute('position');
    const normals = geometry.getAttribute('normal');
    const first = this.positions.length / 3;
    paint.setHex(colour);
    for (let index = 0; index < points.count; index++) {
      position.fromBufferAttribute(points, index).applyMatrix4(matrix);
      normal.fromBufferAttribute(normals, index).applyMatrix3(normalMatrix).normalize();
      position.addScaledVector(normal, lumps(position.x, position.y, position.z) * lump);
      this.positions.push(position.x, position.y, position.z);
      this.normals.push(normal.x, normal.y, normal.z);
      this.colours.push(paint.r, paint.g, paint.b);
    }
    const order = geometry.index ? geometry.index.array : points.count;
    if (typeof order === 'number') {
      for (let index = 0; index < order; index++) this.indices.push(first + index);
    } else {
      for (const index of order) this.indices.push(first + index);
    }
    geometry.dispose();
    return this;
  }

  ball(at, radii, colour, options = {}) {
    const [x, y, z] = Array.isArray(radii) ? radii : [radii, radii, radii];
    const size = Math.max(x, y, z);
    const around = this.segments(size > 0.18 ? 44 : size > 0.06 ? 22 : 12);
    return this.add(new THREE.SphereGeometry(1, around, Math.ceil(around * 0.7)), colour, { at, scale: [x, y, z], ...options });
  }

  /** A rolled worm of clay through the points, with a radius at each and rounded ends. */
  worm(points, radii, colour, options = {}) {
    return this.add(wormGeometry(points, radii, this.segments(16), this.segments(points.length * 8)), colour, options);
  }

  /** A shape turned on a wheel from [radius, height] pairs; an arc below a full turn leaves just the front. */
  turned(profile, colour, { arc = Math.PI * 2, ...options } = {}) {
    const curve = new THREE.SplineCurve(profile.map(([radius, height]) => new THREE.Vector2(radius, height)));
    const outline = curve.getPoints(this.segments(profile.length * 5)).map(point => new THREE.Vector2(Math.max(0, point.x), point.y));
    return this.add(new THREE.LatheGeometry(outline, this.segments(32), -arc / 2, arc), colour, options);
  }

  /** A box with soft edges. */
  block(at, size, radius, colour, options = {}) {
    return this.add(softBoxGeometry(size, radius, this.detail < 0.7 ? COARSE_BOX : FINE_BOX), colour, { at, ...options });
  }

  ring(at, radius, thickness, colour, options = {}) {
    return this.add(new THREE.TorusGeometry(radius, thickness, this.segments(12), this.segments(36)), colour, { at, ...options });
  }

  /** A fluffy band of small balls. */
  fluff(at, radius, size, count, colour, tilt = 0) {
    for (let index = 0; index < count; index++) {
      const angle = (index / count) * Math.PI * 2;
      const across = Math.sin(angle) * radius;
      this.ball([at[0] + Math.cos(angle) * radius, at[1] - across * Math.sin(tilt), at[2] + across * Math.cos(tilt)], size, colour);
    }
    return this;
  }

  build() {
    const geometry = new THREE.BufferGeometry();
    geometry.setAttribute('position', new THREE.Float32BufferAttribute(this.positions, 3));
    geometry.setAttribute('normal', new THREE.Float32BufferAttribute(this.normals, 3));
    geometry.setAttribute('color', new THREE.Float32BufferAttribute(this.colours, 3));
    geometry.setIndex(this.indices);
    return geometry;
  }

  /** @param {THREE.Material} material */
  mesh(material) {
    const mesh = new THREE.Mesh(this.build(), material);
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    return mesh;
  }
}

function wormGeometry(points, radii, around, along) {
  const curve = new THREE.CatmullRomCurve3(points.map(point => new THREE.Vector3(...point)));
  const frames = curve.computeFrenetFrames(along);
  const rings = [];
  const radiusAt = t => {
    const place = t * (radii.length - 1);
    const index = Math.min(radii.length - 2, Math.floor(place));
    return radii.length === 1 ? radii[0] : radii[index] + (radii[index + 1] - radii[index]) * (place - index);
  };
  const capSteps = 4;
  const cap = (t, direction) => {
    const centre = curve.getPointAt(t);
    const tangent = curve.getTangentAt(t);
    for (let step = 0; step < capSteps; step++) {
      const angle = (step / capSteps) * (Math.PI / 2);
      const lift = direction < 0 ? Math.cos(angle) : Math.sin(angle);
      const spread = direction < 0 ? Math.sin(angle) : Math.cos(angle);
      rings.push({ centre: centre.clone().addScaledVector(tangent, direction * lift * radiusAt(t)), radius: Math.max(0.0005, spread * radiusAt(t)), frame: t * along });
    }
  };
  cap(0, -1);
  for (let index = 0; index <= along; index++) {
    rings.push({ centre: curve.getPointAt(index / along), radius: radiusAt(index / along), frame: index });
  }
  cap(1, 1);
  rings.push({ centre: curve.getPointAt(1).addScaledVector(curve.getTangentAt(1), radiusAt(1)), radius: 0.0005, frame: along });

  const positions = [];
  const indices = [];
  rings.forEach((ring, row) => {
    const across = frames.normals[ring.frame];
    const up = frames.binormals[ring.frame];
    for (let step = 0; step < around; step++) {
      const angle = (step / around) * Math.PI * 2;
      const point = ring.centre.clone().addScaledVector(across, Math.cos(angle) * ring.radius).addScaledVector(up, Math.sin(angle) * ring.radius);
      positions.push(point.x, point.y, point.z);
      if (row > 0) {
        const next = (step + 1) % around;
        const here = row * around;
        const before = here - around;
        indices.push(before + step, before + next, here + step, before + next, here + next, here + step);
      }
    }
  });
  const geometry = new THREE.BufferGeometry();
  geometry.setAttribute('position', new THREE.Float32BufferAttribute(positions, 3));
  geometry.setIndex(indices);
  geometry.computeVertexNormals();
  return geometry;
}

function softBoxGeometry([width, height, depth], radius, { steps, edge }) {
  const geometry = new THREE.BoxGeometry(2, 2, 2, steps, steps, steps);
  const points = geometry.getAttribute('position');
  const normals = geometry.getAttribute('normal');
  const half = [width / 2, height / 2, depth / 2];
  const r = Math.min(radius, ...half);
  const spread = (value, extent) => {
    const row = Math.round(((1 - Math.abs(value)) * steps) / 2);
    const fromEdge = row <= edge ? (row / edge) * r : r + ((extent - r) * (row - edge)) / (steps / 2 - edge);
    return Math.sign(value) * (extent - fromEdge);
  };
  for (let index = 0; index < points.count; index++) {
    position.set(spread(points.getX(index), half[0]), spread(points.getY(index), half[1]), spread(points.getZ(index), half[2]));
    const inner = new THREE.Vector3(
      THREE.MathUtils.clamp(position.x, r - half[0], half[0] - r),
      THREE.MathUtils.clamp(position.y, r - half[1], half[1] - r),
      THREE.MathUtils.clamp(position.z, r - half[2], half[2] - r));
    normal.subVectors(position, inner).normalize();
    position.copy(inner).addScaledVector(normal, r);
    points.setXYZ(index, position.x, position.y, position.z);
    normals.setXYZ(index, normal.x, normal.y, normal.z);
  }
  return geometry;
}

export { pointing };
