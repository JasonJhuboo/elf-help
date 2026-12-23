// A pool of glowing sparks that streak, slow, fall and fade. When it is full, the oldest make way.
import * as THREE from '../lib/three.module.min.js';

/** Each spark is drawn a few times along its path, so that it streaks. */
const STREAK = 4;
const STREAK_SECONDS = 0.022;
const BRIGHTNESS = 1.35;

const VERTEX = `
  attribute float size;
  attribute vec4 tint;
  uniform float reach;
  varying vec4 vTint;
  void main() {
    vTint = tint;
    vec4 seen = modelViewMatrix * vec4(position, 1.0);
    gl_PointSize = size * reach / -seen.z;
    gl_Position = projectionMatrix * seen;
  }`;

/** A hot white heart with four thin glints. */
const FRAGMENT = `
  varying vec4 vTint;
  void main() {
    vec2 from = abs(gl_PointCoord * 2.0 - 1.0);
    float away = length(from);
    float heart = exp(-away * away * 14.0);
    float glint = exp(-min(from.x, from.y) * 22.0) * max(0.0, 1.0 - away);
    float strength = min(1.0, heart + glint * 0.75 + exp(-away * away * 4.0) * 0.22) * vTint.a;
    if (strength < 0.01) discard;
    gl_FragColor = vec4(mix(vTint.rgb, vec3(1.0), heart * 0.55) * strength, strength * 0.7);
    #include <tonemapping_fragment>
    #include <colorspace_fragment>
  }`;

const MATERIAL = new THREE.ShaderMaterial({
  uniforms: { reach: { value: 1 } },
  vertexShader: VERTEX,
  fragmentShader: FRAGMENT,
  transparent: true,
  depthWrite: false,
  blending: THREE.CustomBlending,
  blendSrc: THREE.OneFactor,
  blendDst: THREE.OneMinusSrcAlphaFactor,
});

/** @typedef {{ at: THREE.Vector3, velocity: THREE.Vector3, seconds: number, size: number, colour: number, drag?: number, fall?: number, twinkles?: boolean }} Spark */

export class Sparks {
  constructor(capacity) {
    this.capacity = capacity;
    this.next = 0;
    this.live = Array.from({ length: capacity }, () => null);
    const attribute = width => new THREE.BufferAttribute(new Float32Array(capacity * STREAK * width), width);
    this.geometry = new THREE.BufferGeometry();
    this.geometry.setAttribute('position', attribute(3));
    this.geometry.setAttribute('tint', attribute(4));
    this.geometry.setAttribute('size', attribute(1));
    this.points = new THREE.Points(this.geometry, MATERIAL);
    this.points.frustumCulled = false;
    this.points.renderOrder = 5;
    this.points.onBeforeRender = (renderer, scene, camera) => this.measure(renderer, camera);
  }

  /** How many pixels one unit covers, one unit away. */
  measure(renderer, camera) {
    const height = renderer.getRenderTarget()?.height ?? renderer.getDrawingBufferSize(new THREE.Vector2()).y;
    MATERIAL.uniforms.reach.value = height * camera.projectionMatrix.elements[5] * 0.5;
    MATERIAL.uniformsNeedUpdate = true;
  }

  /** @param {Spark} spark */
  add({ at, velocity, seconds, size, colour, drag = 1, fall = 1, twinkles = false }) {
    const tint = new THREE.Color(colour).multiplyScalar(BRIGHTNESS);
    this.live[this.next] = { at: at.clone(), velocity: velocity.clone(), seconds, size, tint, drag, fall, twinkles, age: 0 };
    this.next = (this.next + 1) % this.capacity;
  }

  update(elapsed) {
    this.live.forEach((spark, index) => {
      if (spark) {
        this.move(spark, elapsed);
        this.draw(spark, index);
        this.live[index] = spark.age < spark.seconds ? spark : null;
      }
    });
    Object.values(this.geometry.attributes).forEach(attribute => {
      attribute.needsUpdate = true;
    });
  }

  move(spark, elapsed) {
    spark.age += elapsed;
    spark.velocity.multiplyScalar(Math.exp(-spark.drag * elapsed));
    spark.velocity.y -= spark.fall * elapsed;
    spark.at.addScaledVector(spark.velocity, elapsed);
  }

  draw({ at, velocity, tint, size, age, seconds, twinkles }, index) {
    const { position, tint: tints, size: sizes } = this.geometry.attributes;
    const left = Math.max(0, 1 - age / seconds);
    const flicker = twinkles && left < 0.55 ? 0.35 + 0.65 * Math.abs(Math.sin(age * 23 + index)) : 1;
    for (let ghost = 0; ghost < STREAK; ghost++) {
      const back = ghost * STREAK_SECONDS;
      const slot = index * STREAK + ghost;
      position.setXYZ(slot, at.x - velocity.x * back, at.y - velocity.y * back, at.z - velocity.z * back);
      tints.setXYZW(slot, tint.r, tint.g, tint.b, Math.min(1, left * 1.8) * flicker * (1 - ghost * 0.2));
      sizes.setX(slot, size * (0.45 + 0.55 * left) * (1 - ghost * 0.17));
    }
  }
}
