// The dusk-lit stage every 3D view is drawn on: renderer, camera, moonlight, haze, soft reflections and the miniature lens.
import * as THREE from '../lib/three.module.min.js';
import { ClayPalette } from './clay-material.js';
import { LOOK } from './look.js';
import { TiltShift } from './tilt-shift.js';

const FIELD_OF_VIEW = 28;
const SHADOW_REACH = 11;

export class Stage {
  constructor(canvas, quality) {
    this.canvas = canvas;
    this.quality = quality;
    this.sharpness = 1;
    this.renderer = new THREE.WebGLRenderer({ canvas, antialias: true, powerPreference: 'high-performance' });
    this.renderer.shadowMap.enabled = true;
    this.renderer.shadowMap.type = THREE.PCFSoftShadowMap;
    this.renderer.toneMapping = THREE.NeutralToneMapping;
    this.scene = new THREE.Scene();
    this.scene.background = new THREE.Color(LOOK.sky);
    this.scene.fog = new THREE.Fog(LOOK.sky);
    this.camera = new THREE.PerspectiveCamera(FIELD_OF_VIEW, 1, 0.5, 90);
    this.lens = new TiltShift(this.renderer);
    this.lens.setQuality(quality.tier);
    this.palette = new ClayPalette();
    this.palette.apply(LOOK);
    this.light();
    this.reflect();
    this.resizing = new ResizeObserver(() => this.resize());
    this.resizing.observe(canvas);
    this.resize();
  }

  light() {
    this.fill = new THREE.HemisphereLight(LOOK.fill.sky, LOOK.fill.ground, LOOK.fill.strength);
    this.scene.add(this.fill);
    this.moon = new THREE.DirectionalLight(LOOK.moon.colour, LOOK.moon.strength);
    this.moon.castShadow = true;
    const shadow = this.moon.shadow;
    shadow.mapSize.setScalar(this.quality.shadowMapSize);
    shadow.normalBias = 0.035;
    shadow.bias = -0.0004;
    shadow.radius = 4;
    Object.assign(shadow.camera, { left: -SHADOW_REACH, right: SHADOW_REACH, top: SHADOW_REACH, bottom: -SHADOW_REACH, near: 1, far: 45 });
    this.scene.add(this.moon, this.moon.target);
  }

  /** Swaps moonlight for firelight. */
  goIndoors(indoors) {
    const { sky, fill, moon } = indoors ? LOOK.indoors : LOOK;
    this.scene.background.setHex(sky);
    this.scene.fog.color.setHex(sky);
    this.fill.color.setHex(fill.sky);
    this.fill.groundColor.setHex(fill.ground);
    this.fill.intensity = fill.strength;
    this.moon.color.setHex(moon.colour);
    this.moon.intensity = moon.strength;
  }

  /** Deepens the dusk, from 0 as it always is to 1 for fireworks. */
  darken(share) {
    const { sky, fill, moon, fireworks } = LOOK;
    const left = 1 - share * fireworks.dimming;
    this.scene.background.setHex(sky).lerp(new THREE.Color(fireworks.sky), share);
    this.scene.fog.color.copy(this.scene.background);
    this.fill.intensity = fill.strength * left;
    this.moon.intensity = moon.strength * left;
  }

  /** A soft studio to reflect: dusk above, snow below, the moon and one bright window. */
  reflect() {
    const studio = new THREE.Scene();
    studio.background = new THREE.Color(LOOK.sky);
    const panel = (colour, strength, size, at) => {
      const material = new THREE.MeshBasicMaterial({ color: new THREE.Color(colour).multiplyScalar(strength), side: THREE.DoubleSide });
      const mesh = new THREE.Mesh(new THREE.PlaneGeometry(size, size), material);
      mesh.position.set(...at);
      mesh.lookAt(0, 0, 0);
      studio.add(mesh);
    };
    panel(LOOK.fill.ground, 0.9, 40, [0, -6, 0.01]);
    panel(LOOK.moon.colour, 5, 5, LOOK.moon.from);
    panel(0xffffff, 1.6, 7, [-9, 5, 4]);
    const generator = new THREE.PMREMGenerator(this.renderer);
    this.scene.environment = generator.fromScene(studio, 0.04).texture;
    this.scene.environmentIntensity = LOOK.reflections;
    generator.dispose();
  }

  resize() {
    const width = Math.max(1, this.canvas.clientWidth);
    const height = Math.max(1, this.canvas.clientHeight);
    const ratio = Math.min(devicePixelRatio, this.quality.maxPixelRatio) * this.sharpness;
    this.renderer.setPixelRatio(ratio);
    this.renderer.setSize(width, height, false);
    this.lens.setSize(width, height, ratio);
    this.camera.aspect = width / height;
    this.camera.updateProjectionMatrix();
    this.isBlank = true;
  }

  /** Draws fewer dots for a device that cannot keep up: 1 is every dot it has been given. */
  sharpen(share) {
    if (share !== this.sharpness) {
      this.sharpness = share;
      this.resize();
    }
  }

  /** How far back the camera stands to fit this much of the world across and up the screen. */
  distanceToFit(wide, tall) {
    const half = Math.tan((FIELD_OF_VIEW * Math.PI) / 360);
    return Math.max(tall / (2 * half), wide / (2 * half * this.camera.aspect));
  }

  /** Points the camera down at a place from a distance, with the haze and moonlight following. */
  lookAt(target, distance, pitch) {
    this.camera.position.set(target.x, target.y + Math.sin(pitch) * distance, target.z + Math.cos(pitch) * distance);
    this.camera.lookAt(target);
    this.scene.fog.near = distance + LOOK.fogNear;
    this.scene.fog.far = distance + LOOK.fogFar;
    this.moon.target.position.set(target.x, 0, target.z);
    this.moon.position.set(...LOOK.moon.from).multiplyScalar(1.8).add(this.moon.target.position);
  }

  /** @param {(elapsed: number) => boolean | void} frame false when nothing has moved, so the last picture can stay */
  run(frame) {
    const clock = new THREE.Clock();
    let frames = 0;
    this.renderer.setAnimationLoop(() => {
      if (frame(Math.min(0.1, clock.getDelta())) === false && !this.isBlank) {
        return;
      }
      this.isBlank = false;
      this.lens.render(this.scene, this.camera);
      this.canvas.dataset.frames = String(++frames);
    });
  }

  dispose() {
    this.renderer.setAnimationLoop(null);
    this.resizing.disconnect();
    this.lens.dispose();
    this.renderer.dispose();
  }
}

/** Counts time in the few poses a second of a stop-motion film. */
export class PoseClock {
  constructor() {
    this.time = 0;
    this.posed = 0;
  }

  /** The seconds since the last pose when a new one is due, otherwise zero. */
  tick(elapsed) {
    this.time += elapsed;
    const step = this.time - this.posed;
    if (step < 1 / LOOK.framesPerSecond) {
      return 0;
    }
    this.posed = this.time;
    return step;
  }
}

export function deviceProfile() {
  return {
    coarsePointer: matchMedia('(pointer: coarse)').matches,
    shortSide: Math.min(innerWidth, innerHeight),
    logicalCores: navigator.hardwareConcurrency ?? 0,
  };
}
