// Rockets that climb from a moving place and burst into balls, rings, stars, snowflakes and golden willows.
import * as THREE from '../lib/three.module.min.js';
import { effect } from './audio.js';
import { Sparks } from './sparks.js';

const CAPACITY = 720;
const CLIMB_SECONDS = 0.6;
const DRAG = 2.3;
const COLOURS = [0xff3b4e, 0x3dff8b, 0xffc933, 0x56b8ff, 0xff6ad5, 0xb58bff];
const GOLD = 0xffb52e;
const WHITE = 0xfff1c9;
/** The camera looks down, so flat shapes lean back to face it. */
const SCREEN_UP = new THREE.Vector3(0, Math.cos(0.59), -Math.sin(0.59));
/** Where rockets head for in turn, from wherever the sleigh is: across, up and away. */
const AIMS = [[-1.9, 2.0, -0.4], [1.7, 2.5, -0.8], [0.1, 2.8, -0.2], [-2.8, 1.3, 0.3], [2.7, 1.5, 0]];

const pick = (choices, turn) => choices[turn % choices.length];
const onScreen = (across, up) => new THREE.Vector3(across, 0, 0).addScaledVector(SCREEN_UP, up);
const circle = (count, build) => Array.from({ length: count }, (_, index) => build((index / count) * Math.PI * 2, index));

function ball() {
  return Array.from({ length: 56 }, (_, index) => {
    const height = 1 - (2 * (index + 0.5)) / 56;
    const angle = index * 2.39996;
    const across = Math.sqrt(1 - height * height);
    return new THREE.Vector3(Math.cos(angle) * across, height, Math.sin(angle) * across);
  });
}

function rings() {
  return [...circle(34, angle => onScreen(Math.cos(angle), Math.sin(angle) * 0.9)), ...circle(14, angle => onScreen(Math.cos(angle) * 0.45, Math.sin(angle) * 0.42))];
}

/** Dots along the ten edges of a five-pointed star. */
function star() {
  const corner = index => {
    const angle = Math.PI / 2 + (index * Math.PI) / 5;
    const size = index % 2 ? 0.45 : 1.1;
    return onScreen(Math.cos(angle) * size, Math.sin(angle) * size);
  };
  return Array.from({ length: 50 }, (_, index) => corner(Math.floor(index / 5)).lerp(corner(Math.floor(index / 5) + 1), (index % 5) / 5));
}

function snowflake() {
  return Array.from({ length: 6 }, (_, arm) => {
    const at = (along, turn = 0) => onScreen(Math.sin((arm * Math.PI) / 3 + turn) * along, Math.cos((arm * Math.PI) / 3 + turn) * along);
    return [at(0.25), at(0.48), at(0.7), at(0.92), at(1.14), at(0.82, 0.3), at(0.82, -0.3), at(1.02, 0.26), at(1.02, -0.26)];
  }).flat();
}

const BURSTS = [
  { shape: ball, reach: 1.7, seconds: 1.5, fall: 0.8 },
  { shape: star, reach: 1.5, seconds: 1.7, fall: 0.35 },
  { shape: ball, reach: 1.9, seconds: 2.2, fall: 1.7, colour: GOLD },
  { shape: snowflake, reach: 1.6, seconds: 1.8, fall: 0.35, colour: 0x9fdcff },
  { shape: rings, reach: 1.7, seconds: 1.5, fall: 0.5 },
];

export class Fireworks {
  constructor() {
    this.sparks = new Sparks(CAPACITY);
    this.points = this.sparks.points;
    this.rockets = [];
    this.launched = 0;
    this.flash = { at: new THREE.Vector3(), colour: new THREE.Color(), strength: 0 };
  }

  /** @param {THREE.Vector3} from */
  launch(from) {
    const aim = new THREE.Vector3(...pick(AIMS, this.launched)).add(from);
    this.rockets.push({ from: from.clone(), aim, age: 0, turn: this.launched++ });
    effect('rocket');
  }

  update(elapsed) {
    this.rockets.forEach(rocket => this.climb(rocket, elapsed));
    this.rockets = this.rockets.filter(rocket => rocket.age < CLIMB_SECONDS);
    this.sparks.update(elapsed);
    this.flash.strength *= Math.exp(-elapsed * 4);
  }

  climb(rocket, elapsed) {
    rocket.age += elapsed;
    const share = Math.min(1, rocket.age / CLIMB_SECONDS);
    const at = rocket.from.clone().lerp(rocket.aim, 1 - (1 - share) ** 2);
    const velocity = new THREE.Vector3(Math.random() - 0.5, -1.2 * Math.random(), Math.random() - 0.5);
    this.sparks.add({ at, velocity, seconds: 0.5, size: 0.3, colour: WHITE });
    if (share === 1) {
      this.burst(rocket);
    }
  }

  burst({ aim, turn }) {
    const { shape, reach, seconds, fall, colour = pick(COLOURS, turn) } = pick(BURSTS, turn);
    const second = pick(COLOURS, turn + 2);
    shape().forEach((direction, index) => {
      const isSecond = shape === ball && colour !== GOLD && index % 3 === 0;
      this.sparks.add({
        at: aim,
        velocity: direction.multiplyScalar(reach * DRAG),
        seconds: seconds * (0.85 + Math.random() * 0.3),
        size: 0.4,
        colour: isSecond ? second : colour,
        drag: DRAG,
        fall,
        twinkles: true,
      });
    });
    this.flash.at.copy(aim);
    this.flash.colour.setHex(colour);
    this.flash.strength = 1;
    effect('burst');
  }
}
