// A clay puppet: body parts on pivots, and the walking, breathing, blinking and hat wobbling that move them.
import * as THREE from '../lib/three.module.min.js';
import { ClayBuilder } from './clay-builder.js';

/** @typedef {{ stride: number, bounce: number, armSwing: number, lean: number, stepsPerUnit: number }} Gait */

export class Puppet {
  /** @param {import('./clay-material.js').ClayPalette} palette @param {number} detail @param {Gait} gait */
  constructor(palette, detail, gait) {
    this.palette = palette;
    this.detail = detail;
    this.gait = gait;
    this.root = new THREE.Group();
    this.frame = new THREE.Group();
    this.root.add(this.frame);
    this.parts = {};
    this.pace = 0;
    this.cycle = 0;
    this.gaze = 0;
    this.eyeOpening = 1;
    this.drowsy = false;
    this.waddle = 0.05;
    this.hover = 0;
    this.nod = 0;
    this.seated = false;
  }

  /** Models a part about its own pivot and hangs it on a parent part (or the whole figure). */
  part(name, pivot, model, { parent = null, material = this.palette.clay } = {}) {
    const builder = new ClayBuilder(this.detail);
    model(builder);
    const mesh = builder.mesh(material);
    mesh.position.set(...pivot);
    (parent ? this.parts[parent] : this.frame).add(mesh);
    this.parts[name] = mesh;
    return mesh;
  }

  /** @param {number} time seconds @param {number} step seconds since the last pose @param {number} pace 0..1 @param {number} speed units a second */
  animate(time, step, pace, speed) {
    this.pace += (pace - this.pace) * Math.min(1, step * 12);
    this.cycle += speed * step * this.gait.stepsPerUnit;
    const swing = Math.sin(this.cycle) * this.pace;
    const breath = Math.sin(time * 2.1);
    const { stride, bounce, armSwing, lean } = this.gait;
    const { body, head, armLeft, armRight, legLeft, legRight, eyes, tip } = this.parts;
    legLeft.rotation.x = swing * stride;
    legRight.rotation.x = -swing * stride;
    armLeft.rotation.x = -swing * armSwing;
    armRight.rotation.x = swing * armSwing + this.wave(time);
    this.frame.position.y = Math.abs(Math.cos(this.cycle)) * bounce * this.pace;
    this.frame.rotation.x = lean * this.pace;
    this.frame.rotation.z = Math.sin(this.cycle) * this.waddle * this.pace;
    body.scale.set(1 - breath * 0.006, 1 + breath * 0.012, 1 - breath * 0.006);
    head.rotation.set(breath * 0.02 - 0.12, this.gaze + Math.sin(time * 0.7) * 0.06, Math.sin(time * 0.9) * 0.03 - swing * 0.05);
    eyes.scale.y = this.blink(time) * this.eyeOpening;
    head.rotation.x += this.nod;
    if (this.drowsy) {
      head.rotation.x += 0.24 + breath * 0.05;
    }
    if (this.seated) {
      this.sit(breath);
    }
    this.flourish(time);
    if (tip) {
      tip.rotation.z = Math.sin(time * 1.8) * 0.05 + Math.sin(this.cycle * 2) * 0.16 * this.pace;
    }
  }

  /** Legs out in front, hands on tummy, and a slow rise and fall. */
  sit(breath) {
    const { body, armLeft, armRight, legLeft, legRight } = this.parts;
    legLeft.rotation.set(-1.25, 0.16, 0);
    legRight.rotation.set(-1.25, -0.16, 0);
    armLeft.rotation.set(-0.75, -0.65, 0);
    armRight.rotation.set(-0.75, 0.65, 0);
    body.scale.set(1 + breath * 0.012, 1 + breath * 0.02, 1 + breath * 0.02);
  }

  blink(time) {
    const moment = time % 3.7;
    return moment < 0.14 ? 0.12 : 1;
  }

  /** Extra movement for characters with wings, tails and the like. */
  flourish() {}

  wave() {
    return 0;
  }
}
