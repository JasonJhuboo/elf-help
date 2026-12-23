// The clay surface: one material painted by vertex colour, with thumb dents and fingerprints pressed into it from a
// small generated texture laid on from three sides, so no model needs texture coordinates and nothing is downloaded.
import * as THREE from '../lib/three.module.min.js';
import { seededRandom } from './clay-builder.js';

const SIZE = 256;

/** A tiling height picture: soft hand-smoothed lumps, thumb dents and a few ridged fingerprints. */
function clayHeights(fingerprints) {
  const random = seededRandom(24);
  const heights = new Float32Array(SIZE * SIZE);
  const press = (centreX, centreY, radius, depth, ridges) => {
    const reach = Math.ceil(radius);
    const tilt = random() * Math.PI;
    for (let dy = -reach; dy <= reach; dy++) {
      for (let dx = -reach; dx <= reach; dx++) {
        const u = (dx * Math.cos(tilt) + dy * Math.sin(tilt)) / radius;
        const v = (dy * Math.cos(tilt) - dx * Math.sin(tilt)) / (radius * 0.72);
        const distance = Math.hypot(u, v);
        if (distance < 1) {
          const falloff = (1 - distance * distance) ** 2;
          const ridge = ridges ? Math.sin(Math.hypot(u, v * 1.3 + 0.25) * 34) * 0.05 : 0;
          const x = (centreX + dx + SIZE) % SIZE;
          const y = (centreY + dy + SIZE) % SIZE;
          heights[y * SIZE + x] -= depth * falloff * (1 + ridge);
        }
      }
    }
  };
  for (let index = 0; index < 90; index++) {
    press(Math.floor(random() * SIZE), Math.floor(random() * SIZE), 14 + random() * 30, (random() - 0.35) * 5, false);
  }
  for (let index = 0; index < fingerprints; index++) {
    press(Math.floor(random() * SIZE), Math.floor(random() * SIZE), 26 + random() * 12, 5, true);
  }
  return heights;
}

function clayTexture(fingerprints) {
  const heights = clayHeights(fingerprints);
  const at = (x, y) => heights[((y + SIZE) % SIZE) * SIZE + ((x + SIZE) % SIZE)];
  const pixels = new Uint8Array(SIZE * SIZE * 4);
  for (let y = 0; y < SIZE; y++) {
    for (let x = 0; x < SIZE; x++) {
      const slopeX = (at(x - 1, y) - at(x + 1, y)) * 0.9;
      const slopeY = (at(x, y - 1) - at(x, y + 1)) * 0.9;
      const cell = (y * SIZE + x) * 4;
      pixels[cell] = 127.5 + 127.5 * Math.max(-1, Math.min(1, slopeX));
      pixels[cell + 1] = 127.5 + 127.5 * Math.max(-1, Math.min(1, slopeY));
      pixels[cell + 2] = Math.max(0, Math.min(255, 150 + at(x, y) * 10));
      pixels[cell + 3] = 255;
    }
  }
  const texture = new THREE.DataTexture(pixels, SIZE, SIZE);
  texture.wrapS = THREE.RepeatWrapping;
  texture.wrapT = THREE.RepeatWrapping;
  texture.magFilter = THREE.LinearFilter;
  texture.minFilter = THREE.LinearMipmapLinearFilter;
  texture.generateMipmaps = true;
  texture.anisotropy = 4;
  texture.needsUpdate = true;
  return texture;
}

const SURFACE = `
  vec3 clayAxis = pow(abs(normalize(vClayNormal)), vec3(4.0));
  clayAxis /= clayAxis.x + clayAxis.y + clayAxis.z;
  vec3 clayX = texture2D(clayMap, vClayPosition.zy).xyz;
  vec3 clayY = texture2D(clayMap, vClayPosition.xz + 0.37).xyz;
  vec3 clayZ = texture2D(clayMap, vClayPosition.xy + 0.71).xyz;
  float clayDepth = dot(vec3(clayX.z, clayY.z, clayZ.z), clayAxis);
  diffuseColor.rgb *= 1.0 + (clayDepth - 0.58) * 0.35 * min(1.0, thumbprints);`;

const BENT_NORMAL = `
  vec3 clayBend = vec3(0.0, clayX.y - 0.5, clayX.x - 0.5) * clayAxis.x
    + vec3(clayY.x - 0.5, 0.0, clayY.y - 0.5) * clayAxis.y
    + vec3(clayZ.xy - 0.5, 0.0) * clayAxis.z;
  normal = normalize(normalMatrix * (normalize(vClayNormal) + clayBend * 2.0 * thumbprints));`;

const RIM = `
  float clayRim = pow(1.0 - saturate(dot(normal, normalize(vViewPosition))), 3.0);
  outgoingLight += diffuseColor.rgb * clayRim * rimLight * 3.0;`;

/** The clay, snow, gloss, ice and glowing materials every model is painted with. */
export class ClayPalette {
  constructor() {
    const clay = clayTexture(5);
    const snow = clayTexture(0);
    this.finish = { thumbprints: { value: 0.5 }, rimLight: { value: 0.1 } };
    this.clay = this.make(clay, 1.15, 1);
    this.snow = this.make(snow, 0.33, 0.6);
    this.shiny = new THREE.MeshPhysicalMaterial({ vertexColors: true, roughness: 0.12, clearcoat: 1 });
    this.ice = new THREE.MeshPhysicalMaterial({ vertexColors: true, roughness: 0.34, clearcoat: 0.6, clearcoatRoughness: 0.32 });
    this.glass = new THREE.MeshPhysicalMaterial({ vertexColors: true, roughness: 0.06, clearcoat: 1, transparent: true, opacity: 0.2, depthWrite: false });
    this.glow = new THREE.MeshBasicMaterial({ vertexColors: true });
  }

  /** @param {THREE.Texture} texture  @param {number} scale repeats of the dents per unit  @param {number} depth their share of the full depth */
  make(texture, scale, depth) {
    const material = new THREE.MeshStandardMaterial({ vertexColors: true });
    material.onBeforeCompile = shader => {
      shader.uniforms.clayMap = { value: texture };
      shader.uniforms.thumbprints = this.finish.thumbprints;
      shader.uniforms.rimLight = this.finish.rimLight;
      shader.vertexShader = shader.vertexShader
        .replace('#include <common>', '#include <common>\nvarying vec3 vClayPosition;\nvarying vec3 vClayNormal;')
        .replace('#include <begin_vertex>', `#include <begin_vertex>\nvClayPosition = position * ${scale.toFixed(3)};\nvClayNormal = normal;`);
      shader.fragmentShader = shader.fragmentShader
        .replace('#include <common>', '#include <common>\nuniform sampler2D clayMap;\nuniform float thumbprints;\nuniform float rimLight;\nuniform mat3 normalMatrix;\nvarying vec3 vClayPosition;\nvarying vec3 vClayNormal;')
        .replace('#include <color_fragment>', `#include <color_fragment>\n${SURFACE}`)
        .replace('#include <normal_fragment_maps>', `#include <normal_fragment_maps>\n${BENT_NORMAL.replace('* thumbprints', `* thumbprints * ${depth.toFixed(3)}`)}`)
        .replace('#include <opaque_fragment>', `${RIM}\n#include <opaque_fragment>`);
    };
    material.customProgramCacheKey = () => `clay-${scale}-${depth}`;
    return material;
  }

  /** @param {typeof import('./look.js').LOOK} look */
  apply(look) {
    this.finish.thumbprints.value = look.thumbprints;
    this.finish.rimLight.value = look.rim;
    this.clay.roughness = look.roughness;
    this.snow.roughness = Math.min(0.95, look.roughness + 0.2);
    for (const material of [this.clay, this.snow, this.shiny, this.ice, this.glass]) {
      material.envMapIntensity = look.reflections;
    }
    this.glow.color.setScalar(look.glow);
  }
}
