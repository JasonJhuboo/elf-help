// One area as it is drawn: its ground or room, its props, lamps, chimney smoke and the people who live there.
import * as THREE from '../lib/three.module.min.js';
import { createSanta } from './clauses.js';
import { setMood } from './faces.js';
import { Land } from './ground.js';
import { Room } from './room.js';
import { SleighFlight, forgetFlight, seatInSleigh } from './sleigh-flight.js';
import { CHIMNEYS, LIGHT_POINTS, createScenery } from './scenery.js';
import { Smoke, Snores } from './weather.js';

const UP = new THREE.Vector3(0, 1, 0);
const radians = degrees => (degrees * Math.PI) / 180;

export class AreaScene {
  /** @param {{ id: string, room: { width: number, depth: number } | null, props: object[] }} area */
  constructor(area, palette, detail) {
    this.area = area;
    this.floor = area.room ? new Room(area.id, area.room.width, area.room.depth) : new Land(area.id);
    this.group = new THREE.Group();
    const heightAt = (x, z) => this.floor.heightAt(x, z);
    this.group.add(this.floor.createMesh(palette, detail), ...createScenery(area, palette, detail, heightAt));
    this.lamps = area.props.flatMap(prop => (LIGHT_POINTS[prop.kind] ?? []).map(offset => this.placeOn(prop, offset)));
    this.puffs = area.props.filter(prop => CHIMNEYS[prop.kind]).map(prop => new Smoke(this.placeOn(prop, CHIMNEYS[prop.kind]), palette.snow));
    this.puffs.forEach(puff => this.group.add(puff.group));
    this.sleeper = this.seatSanta(area.props.find(prop => prop.kind === 'SleepingSanta'), palette, detail);
    this.driver = this.seatDriver(area.props.find(prop => prop.kind === 'Sleigh'), palette, detail);
    this.flight = this.launch(area.props.some(prop => prop.kind === 'FlyingSleigh'), palette, detail);
  }

  placeOn(prop, [x, y, z]) {
    return new THREE.Vector3(x, y, z).multiplyScalar(prop.scale).applyAxisAngle(UP, radians(prop.turnDegrees))
      .add(new THREE.Vector3(prop.x, this.floor.heightAt(prop.x, prop.z), prop.z));
  }

  seatSanta(prop, palette, detail) {
    if (!prop) {
      return null;
    }
    const santa = createSanta(palette, detail);
    santa.seated = true;
    setMood(santa, 'Sleepy');
    santa.root.position.copy(this.placeOn(prop, [0, 0.3, 0.08]));
    santa.root.rotation.y = radians(prop.turnDegrees);
    const snores = new Snores(this.placeOn(prop, [0.45, 2.3, 0.3]), palette.glow, detail);
    this.puffs.push(snores);
    this.group.add(santa.root, snores.group);
    return santa;
  }

  /** Santa, ready to go. */
  seatDriver(prop, palette, detail) {
    if (!prop) {
      return null;
    }
    const santa = seatInSleigh(palette, detail);
    santa.root.position.add(this.placeOn(prop, [0, 0, 0]));
    this.group.add(santa.root);
    return santa;
  }

  launch(isFlying, palette, detail) {
    if (!isFlying) {
      forgetFlight();
      return null;
    }
    const flight = new SleighFlight(palette, detail);
    this.group.add(flight.group, flight.fireworks.points);
    return flight;
  }

  update(time) {
    this.puffs.forEach(puff => puff.update(time));
  }

  pose(time, step) {
    this.sleeper?.animate(time * 0.6, step, 0, 0);
    this.driver?.animate(time, step, 0, 0);
    this.flight?.pose(time, step);
  }

  dispose() {
    this.group.removeFromParent();
    this.group.traverse(object => object.geometry?.dispose());
  }
}
