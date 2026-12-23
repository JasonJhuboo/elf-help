// The character viewer for graphics round 2: everyone in a line, or one on a turntable with a chosen mood and walk.
import * as THREE from '../lib/three.module.min.js';
import { CAST } from './cast.js';
import { setMood } from './faces.js';
import { PoseClock, Stage, deviceProfile } from './stage.js';

const GROUP = ['Hoot', 'Santa', 'Mrs Claus', 'Juniper', 'Bramble', 'Grub', 'Waddles', 'Pip', 'Tansy', 'Nub'];
const BACK_ROW = 6;
const FRONT_PLACES = [-2.55, -1.27, 1.27, 2.6];

/** @type {CastView | null} */
let view = null;

export { deviceProfile };

export function start(canvas, quality) {
  view = new CastView(canvas, quality);
}

export function show(choice) {
  view?.show(choice);
}

export function stop() {
  view?.stage.dispose();
  view = null;
}

class CastView {
  constructor(canvas, quality) {
    this.stage = new Stage(canvas, quality);
    this.poses = new PoseClock();
    this.puppets = Object.fromEntries(Object.entries(CAST).map(([name, create]) => [name, create(this.stage.palette, quality.detail)]));
    this.choice = { who: 'Everyone', mood: 'Neutral', walking: false, turning: false };
    this.angle = 0;
    this.addFloor();
    this.stage.scene.add(...Object.values(this.puppets).map(puppet => puppet.root));
    const lantern = new THREE.PointLight(0xffb45e, 22, 14, 1.5);
    lantern.position.set(3.2, 3.4, 3.4);
    this.stage.scene.add(lantern);
    this.show(this.choice);
    this.stage.run(elapsed => this.frame(elapsed));
  }

  addFloor() {
    const geometry = new THREE.CircleGeometry(8, 64).rotateX(-Math.PI / 2);
    const white = new Float32Array(geometry.getAttribute('position').count * 3).fill(0.9);
    geometry.setAttribute('color', new THREE.BufferAttribute(white, 3));
    const floor = new THREE.Mesh(geometry, this.stage.palette.snow);
    floor.receiveShadow = true;
    this.stage.scene.add(floor);
  }

  show(choice) {
    this.choice = choice;
    this.angle = choice.angle ?? 0;
    for (const [name, puppet] of Object.entries(this.puppets)) {
      const everyone = choice.who === 'Everyone';
      puppet.root.visible = everyone || choice.who === name;
      puppet.root.position.copy(everyone ? this.placeInGroup(name) : new THREE.Vector3());
      setMood(puppet, choice.mood);
    }
    const bounds = new THREE.Box3().setFromObject(this.puppets[choice.who]?.root ?? new THREE.Group());
    this.height = Math.max(1.1, bounds.max.y + (this.puppets[choice.who]?.hover ?? 0));
  }

  placeInGroup(name) {
    const index = GROUP.indexOf(name);
    const back = index < BACK_ROW;
    const across = back ? (index - (BACK_ROW - 1) / 2) * 1.45 : FRONT_PLACES[index - BACK_ROW];
    return new THREE.Vector3(across, 0, back ? -0.7 : 1.1);
  }

  frame(elapsed) {
    const step = this.poses.tick(elapsed);
    const pace = this.choice.walking ? 1 : 0;
    if (this.choice.turning) {
      this.angle += elapsed * 0.7;
    }
    Object.values(this.puppets).filter(puppet => puppet.root.visible).forEach((puppet, index) => {
      puppet.root.rotation.y = this.angle;
      if (step > 0) {
        puppet.animate(this.poses.time + index * 0.61, step, pace, pace * 1.6);
      }
    });
    this.frameCamera();
  }

  frameCamera() {
    if (this.choice.who === 'Everyone') {
      this.stage.lookAt(new THREE.Vector3(0, 1, 0), this.stage.distanceToFit(9.8, 5), 0.3);
      return;
    }
    const height = this.height;
    this.stage.lookAt(new THREE.Vector3(0, height * 0.52, 0), this.stage.distanceToFit(height * 1.25, height * 1.5), 0.26);
  }
}
