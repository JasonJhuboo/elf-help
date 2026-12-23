// The tilt-shift pass, adapted from the Stormcrag RPG's toy style: the scene is drawn into a texture, a half-size copy is
// blurred across then down, and the two are blended by a vertical mask so the world looks like a photographed miniature.
// The scene target holds linear high-range colour; the last pass does the tone mapping and the screen colour space.
import * as THREE from '../lib/three.module.min.js';
import { TILT_SHIFT, blurSize, blurWeights, tiltShiftTier } from './tilt-shift-logic.js';

const VERTEX = `
varying vec2 vUv;
void main() {
  vUv = position.xy * 0.5 + 0.5;
  gl_Position = vec4(position.xy, 0.0, 1.0);
}`;

const BLUR_FRAGMENT = `
uniform sampler2D source;
uniform vec2 texelStep;
uniform float weights[TAPS + 1];
varying vec2 vUv;
void main() {
  vec3 sum = texture2D(source, vUv).rgb * weights[0];
  for (int k = 1; k <= TAPS; k++) {
    vec2 offset = texelStep * float(k);
    sum += (texture2D(source, vUv + offset).rgb + texture2D(source, vUv - offset).rgb) * weights[k];
  }
  gl_FragColor = vec4(sum, 1.0);
}`;

const COMPOSITE_FRAGMENT = `
uniform sampler2D sharp;
uniform sampler2D blurred;
uniform vec4 look;
uniform float vignetteStrength;
varying vec2 vUv;
void main() {
  // tiltMask and vignette of tilt-shift-logic.js.
  float mask = smoothstep(look.y, look.y + look.z, abs(vUv.y - look.x));
  vec3 colour = mix(texture2D(sharp, vUv).rgb, texture2D(blurred, vUv).rgb, mask);
  float luma = dot(colour, vec3(0.2126, 0.7152, 0.0722));
  colour = max(mix(vec3(luma), colour, look.w), 0.0);
  float corner = length(vec2(vUv.x - 0.5, (vUv.y - 0.5) * 0.9));
  colour *= 1.0 - vignetteStrength * smoothstep(0.32, 0.78, corner);
  gl_FragColor = vec4(colour, 1.0);
  #include <tonemapping_fragment>
  #include <colorspace_fragment>
}`;

export class TiltShift {
  /**
   * @param {THREE.WebGLRenderer} renderer
   */
  constructor(renderer) {
    this.renderer = renderer;
    // Off until the page sets the quality tier (a phone gets the low tier, with no pass): nothing is allocated before then.
    this.tier = tiltShiftTier('low');
    this.width = 1;
    this.height = 1;
    /** @type {THREE.WebGLRenderTarget | null} */
    this.sceneTarget = null;
    /** @type {THREE.WebGLRenderTarget | null} */
    this.across = null;
    /** @type {THREE.WebGLRenderTarget | null} */
    this.down = null;
    this.camera = new THREE.OrthographicCamera(-1, 1, 1, -1, 0, 1);
    // One triangle covering the screen.
    this.geometry = new THREE.BufferGeometry();
    this.geometry.setAttribute('position', new THREE.Float32BufferAttribute([-1, -1, 0, 3, -1, 0, -1, 3, 0], 3));
    /** @type {THREE.ShaderMaterial | null} */
    this.blur = null;
    this.composite = new THREE.ShaderMaterial({
      uniforms: {
        sharp: { value: null },
        blurred: { value: null },
        look: { value: new THREE.Vector4(TILT_SHIFT.focus, TILT_SHIFT.band, TILT_SHIFT.feather, TILT_SHIFT.saturation) },
        vignetteStrength: { value: TILT_SHIFT.vignette },
      },
      vertexShader: VERTEX,
      fragmentShader: COMPOSITE_FRAGMENT,
      depthTest: false,
      depthWrite: false,
    });
    this.quad = new THREE.Mesh(this.geometry, this.composite);
    this.quad.frustumCulled = false;
    this.quadScene = new THREE.Scene();
    this.quadScene.add(this.quad);
    this.buildBlur();
  }

  /** Whether the pass runs on this tier (else render draws the scene straight to the screen). */
  get enabled() {
    return this.tier.enabled;
  }

  /**
   * The target the scene is drawn into on this tier, so shader programs built ahead (shader-warm.js) match the draw's; null
   * when the pass is off and the scene goes straight to the screen.
   * @returns {THREE.WebGLRenderTarget | null}
   */
  compileTarget() {
    if (!this.tier.enabled) {
      return null;
    }
    this.ensureTargets();
    return this.sceneTarget;
  }

  /**
   * The render quality changed: the pass turns on or off, and the blur's taps and the scene's multisampling follow the tier.
   * @param {string} name
   */
  setQuality(name) {
    const tier = tiltShiftTier(name);
    if (tier === this.tier) {
      return;
    }
    const rebuildTargets = tier.samples !== this.tier.samples || tier.enabled !== this.tier.enabled;
    const rebuildBlur = tier.taps !== this.tier.taps;
    this.tier = tier;
    if (rebuildBlur) {
      this.buildBlur();
    }
    if (rebuildTargets) {
      this.disposeTargets();
      this.ensureTargets();
    }
  }

  /**
   * The drawing buffer's size changed (CSS size times the pixel ratio): the targets follow.
   * @param {number} cssWidth
   * @param {number} cssHeight
   * @param {number} pixelRatio
   */
  setSize(cssWidth, cssHeight, pixelRatio) {
    const width = Math.max(1, Math.round(cssWidth * pixelRatio));
    const height = Math.max(1, Math.round(cssHeight * pixelRatio));
    if (width === this.width && height === this.height && this.sceneTarget) {
      return;
    }
    this.width = width;
    this.height = height;
    if (this.sceneTarget) {
      const half = blurSize(width, height);
      this.sceneTarget.setSize(width, height);
      this.across?.setSize(half.width, half.height);
      this.down?.setSize(half.width, half.height);
      this.updateSteps();
    } else {
      this.ensureTargets();
    }
  }

  /**
   * Draws the scene through the pass (or straight to the screen when it is off).
   * @param {THREE.Scene} scene
   * @param {THREE.Camera} camera
   */
  render(scene, camera) {
    const renderer = this.renderer;
    if (!this.tier.enabled) {
      renderer.render(scene, camera);
      return;
    }
    this.ensureTargets();
    const sceneTarget = /** @type {THREE.WebGLRenderTarget} */ (this.sceneTarget);
    const across = /** @type {THREE.WebGLRenderTarget} */ (this.across);
    const down = /** @type {THREE.WebGLRenderTarget} */ (this.down);
    const blur = /** @type {THREE.ShaderMaterial} */ (this.blur);
    renderer.setRenderTarget(sceneTarget);
    renderer.render(scene, camera);

    this.quad.material = blur;
    blur.uniforms.source.value = sceneTarget.texture;
    blur.uniforms.texelStep.value.copy(this.stepAcross);
    renderer.setRenderTarget(across);
    renderer.render(this.quadScene, this.camera);

    blur.uniforms.source.value = across.texture;
    blur.uniforms.texelStep.value.copy(this.stepDown);
    renderer.setRenderTarget(down);
    renderer.render(this.quadScene, this.camera);

    this.quad.material = this.composite;
    this.composite.uniforms.sharp.value = sceneTarget.texture;
    this.composite.uniforms.blurred.value = down.texture;
    renderer.setRenderTarget(null);
    renderer.render(this.quadScene, this.camera);
  }

  /** Makes the blur material for the tier's taps (its loop length is a define, so a new tier compiles a new one). */
  buildBlur() {
    this.blur?.dispose();
    const taps = Math.max(1, this.tier.taps);
    this.blur = new THREE.ShaderMaterial({
      defines: { TAPS: taps },
      uniforms: {
        source: { value: null },
        texelStep: { value: new THREE.Vector2() },
        weights: { value: blurWeights(taps) },
      },
      vertexShader: VERTEX,
      fragmentShader: BLUR_FRAGMENT,
      depthTest: false,
      depthWrite: false,
    });
    this.stepAcross = new THREE.Vector2();
    this.stepDown = new THREE.Vector2();
    this.updateSteps();
  }

  /** The blur's step between taps, across and down, in the half-size targets' texture space. */
  updateSteps() {
    const half = blurSize(this.width, this.height);
    this.stepAcross?.set(TILT_SHIFT.spread / half.width, 0);
    this.stepDown?.set(0, TILT_SHIFT.spread / half.height);
  }

  /** The three targets, when the pass is on and they do not exist yet. */
  ensureTargets() {
    if (this.sceneTarget || !this.tier.enabled) {
      return;
    }
    const options = { type: THREE.HalfFloatType, depthBuffer: false, generateMipmaps: false, minFilter: THREE.LinearFilter, magFilter: THREE.LinearFilter };
    const half = blurSize(this.width, this.height);
    this.sceneTarget = new THREE.WebGLRenderTarget(this.width, this.height, { ...options, depthBuffer: true, samples: this.tier.samples });
    this.across = new THREE.WebGLRenderTarget(half.width, half.height, options);
    this.down = new THREE.WebGLRenderTarget(half.width, half.height, options);
    this.updateSteps();
  }

  disposeTargets() {
    this.sceneTarget?.dispose();
    this.across?.dispose();
    this.down?.dispose();
    this.sceneTarget = null;
    this.across = null;
    this.down = null;
  }

  dispose() {
    this.disposeTargets();
    this.blur?.dispose();
    this.composite.dispose();
    this.geometry.dispose();
  }
}
