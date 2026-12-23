// Santa's sleigh taking off, then circling over the clearing for as long as anybody is watching.
import * as THREE from '../lib/three.module.min.js';
import { effect } from './audio.js';
import { createSanta } from './clauses.js';
import { ClayBuilder } from './clay-builder.js';
import { setMood } from './faces.js';
import { Fireworks } from './fireworks.js';
import { reindeerTeam, sleigh } from './scenery-council.js';

const HEIGHT = 2.7;
const CLIMB_SECONDS = 5;
/** Radians a second round the circle. */
const PACE = 0.5;
const START = { x: -1.2, z: -1.1 };
const ACROSS = 5;
const DEEP = 1.4;
/** Sparks a second from the runners and from the hooves. */
const RUNNER_SPARKS = 80;
const HOOF_SPARKS = 22;
const SPARK_COLOURS = [0xffc23d, 0xffe9a8, 0xff8a2b];
const TOY_SACK = [-0.72, 2.1, 0];
const FIRST_ROCKET = 1.6;
/** Seconds between rockets while people talk, and once the story is over. */
const ROCKET_GAP = { calm: 1.3, grand: 0.65 };
const SEAT = [0.05, 0.62, 0];

/** When it took off, so that it flies on if the scene has to be built again. */
let takeOff = null;

export const forgetFlight = () => {
  takeOff = null;
};

export function seatInSleigh(palette, detail) {
  const santa = createSanta(palette, detail);
  santa.seated = true;
  setMood(santa, 'Happy');
  santa.root.position.set(...SEAT);
  santa.root.rotation.y = Math.PI / 2;
  santa.root.scale.setScalar(0.82);
  return santa;
}

export class SleighFlight {
  constructor(palette, detail) {
    this.group = new THREE.Group();
    this.santa = seatInSleigh(palette, detail);
    const kit = { clay: new ClayBuilder(detail), snow: new ClayBuilder(detail), glow: new ClayBuilder(detail) };
    const place = (at, build) => Object.values(kit).reduce((inner, part) => () => part.placed(at, 0, 1, inner), build)();
    place([0, 0, 0], () => sleigh(kit));
    place([3.1, 0, 0], () => reindeerTeam(kit));
    this.group.add(this.santa.root, ...Object.entries(kit).map(([name, part]) => part.mesh(palette[name])));
    this.fireworks = new Fireworks();
    this.sparksOwed = { runners: 0, hooves: 0 };
    this.untilRocket = FIRST_ROCKET;
  }

  pose(time, step) {
    if (takeOff === null) {
      takeOff = time;
      effect('jingle');
    }
    const flown = Math.max(0, time - takeOff);
    const angle = flown * PACE;
    const climb = THREE.MathUtils.smoothstep(flown, 0, CLIMB_SECONDS);
    this.group.position.set(START.x + Math.sin(angle) * ACROSS, HEIGHT * climb + Math.sin(time * 1.6) * 0.12 * climb, START.z - DEEP * (1 - Math.cos(angle)));
    this.group.rotation.set(0, Math.atan2(DEEP * Math.sin(angle), ACROSS * Math.cos(angle)), 0.22 * Math.sin(climb * Math.PI), 'YXZ');
    this.santa.animate(time, step, 0, 0);
  }

  /** Sparks fly every frame, between the sleigh's own slower poses. */
  sparkle(elapsed, isGrand) {
    this.group.updateMatrixWorld();
    this.shed('runners', RUNNER_SPARKS * elapsed, () => this.addSpark([-1.1 - Math.random() * 0.3, 0.1, Math.random() < 0.5 ? 0.52 : -0.52], 2.6, 0.34));
    this.shed('hooves', HOOF_SPARKS * elapsed, () => this.addSpark([2.3 + Math.floor(Math.random() * 4) * 0.5, 0.05, Math.random() < 0.5 ? 0.42 : -0.42], 0.8, 0.22));
    this.untilRocket -= elapsed;
    if (this.untilRocket <= 0) {
      this.untilRocket = isGrand ? ROCKET_GAP.grand : ROCKET_GAP.calm;
      this.fireworks.launch(this.group.localToWorld(new THREE.Vector3(...TOY_SACK)));
    }
    this.fireworks.update(elapsed);
  }

  /** Adds whole sparks, carrying the fraction over to the next frame. */
  shed(from, due, add) {
    this.sparksOwed[from] += due;
    for (; this.sparksOwed[from] >= 1; this.sparksOwed[from]--) {
      add();
    }
  }

  addSpark(place, speed, size) {
    const back = new THREE.Vector3(-speed * (0.5 + Math.random()), Math.random() * 1.1, (Math.random() - 0.5) * 1.3);
    this.fireworks.sparks.add({
      at: this.group.localToWorld(new THREE.Vector3(...place)),
      velocity: back.applyQuaternion(this.group.quaternion),
      seconds: 0.5 + Math.random() * 0.8,
      size,
      colour: SPARK_COLOURS[Math.floor(Math.random() * SPARK_COLOURS.length)],
      fall: 1.9,
      twinkles: true,
    });
  }
}
