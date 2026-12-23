// Falling snow that stays around the camera's subject, and puffs of smoke from the workshop chimney.
import * as THREE from '../lib/three.module.min.js';
import { ClayBuilder, seededRandom } from './clay-builder.js';

const BOX = { across: 22, height: 10, deep: 20 };

function flakePicture() {
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = 32;
  const pen = canvas.getContext('2d');
  const shade = pen.createRadialGradient(16, 16, 4, 16, 16, 15);
  shade.addColorStop(0, 'rgba(255,255,255,1)');
  shade.addColorStop(1, 'rgba(255,255,255,0)');
  pen.fillStyle = shade;
  pen.fillRect(0, 0, 32, 32);
  return new THREE.CanvasTexture(canvas);
}

export class Snowfall {
  constructor(count) {
    const random = seededRandom(5);
    this.seeds = Array.from({ length: count }, () => ({ x: random() * BOX.across, y: random() * BOX.height, z: random() * BOX.deep, speed: 0.5 + random() * 0.5, sway: random() * 6 }));
    this.positions = new THREE.BufferAttribute(new Float32Array(count * 3), 3);
    const geometry = new THREE.BufferGeometry().setAttribute('position', this.positions);
    this.points = new THREE.Points(geometry, new THREE.PointsMaterial({ map: flakePicture(), size: 0.13, transparent: true, depthWrite: false, opacity: 0.9 }));
    this.points.frustumCulled = false;
  }

  update(time, centre) {
    const wrap = (value, middle, size) => middle - size / 2 + ((((value - middle) % size) + size) % size);
    this.seeds.forEach((flake, index) => {
      this.positions.setXYZ(index,
        wrap(flake.x + Math.sin(time * 0.5 + flake.sway) * 0.4, centre.x, BOX.across),
        (((flake.y - time * flake.speed) % BOX.height) + BOX.height) % BOX.height,
        wrap(flake.z + Math.cos(time * 0.4 + flake.sway) * 0.3, centre.z, BOX.deep));
    });
    this.positions.needsUpdate = true;
  }
}

export class Smoke {
  /** @param {THREE.Vector3} source @param {THREE.Material} material */
  constructor(source, material) {
    const ball = new THREE.SphereGeometry(1, 16, 12);
    ball.setAttribute('color', new THREE.BufferAttribute(new Float32Array(ball.getAttribute('position').count * 3).fill(0.85), 3));
    this.source = source;
    this.puffs = Array.from({ length: 5 }, () => new THREE.Mesh(ball, material));
    this.group = new THREE.Group().add(...this.puffs);
  }

  update(time) {
    this.puffs.forEach((puff, index) => {
      const age = (time * 0.16 + index / this.puffs.length) % 1;
      puff.position.set(this.source.x + age * 0.8 + Math.sin(age * 7 + index) * 0.1, this.source.y + age * 1.9, this.source.z);
      puff.scale.setScalar(0.32 * Math.sin(Math.PI * Math.min(1, age * 1.02)) + 0.001);
    });
  }
}

/** Zs that float up from a sleeper. */
export class Snores {
  constructor(source, material, detail) {
    this.source = source;
    this.letters = Array.from({ length: 3 }, () => {
      const clay = new ClayBuilder(detail);
      clay.worm([[-0.1, 0.12, 0], [0.1, 0.12, 0]], [0.026], 0xbfd4ff, { lump: 0 });
      clay.worm([[0.1, 0.12, 0], [-0.1, -0.12, 0]], [0.026], 0xbfd4ff, { lump: 0 });
      clay.worm([[-0.1, -0.12, 0], [0.1, -0.12, 0]], [0.026], 0xbfd4ff, { lump: 0 });
      const letter = clay.mesh(material);
      letter.castShadow = false;
      return letter;
    });
    this.group = new THREE.Group().add(...this.letters);
  }

  update(time) {
    this.letters.forEach((letter, index) => {
      const age = (time * 0.22 + index / this.letters.length) % 1;
      letter.position.set(this.source.x + age * 0.5 + Math.sin(age * 6) * 0.08, this.source.y + age * 0.95, this.source.z);
      letter.rotation.z = Math.sin(age * 5) * 0.2;
      letter.scale.setScalar(Math.sin(Math.PI * age) * (0.7 + age * 0.7) + 0.001);
    });
  }
}
