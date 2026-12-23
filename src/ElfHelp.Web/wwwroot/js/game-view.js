// The game's 3D view. .NET starts it, tells it which area to show and sets its mode: 'menu' drifts gently over the scene, 'dress' shows Pip off,
// 'walk' hands the controls to .NET each frame and draws the poses it gets back, 'talk' moves in close, and 'busy' waits
// behind a panel.
import * as THREE from '../lib/three.module.min.js';
import { AreaScene } from './area-scene.js';
import { footstep, surround } from './audio.js';
import { CAST } from './cast.js';
import { Controls } from './controls.js';
import { setMood } from './faces.js';
import { FrameMeter } from './frame-meter.js';
import { GuideStar, Twinkles } from './guide-star.js';
import { LOOK } from './look.js';
import { createPip } from './pip.js';
import { PoseClock, Stage, deviceProfile } from './stage.js';
import { Snowfall } from './weather.js';

const PITCH = (34 * Math.PI) / 180;
const PLAY = { tall: 7.7, wide: 6.5, lift: 0.8, ahead: -1.25, follow: 5 };
const TALK = { tall: 5.3, wide: 4.2, lift: 0.75, ahead: 0.55 };
/** The whole clearing and the air above it, leaning after the sleigh. */
const FLIGHT = { tall: 12.6, wide: 8.8, y: 2.5, lean: 0.3 };
/** At the very end the show moves over for the last panel: beside it on a wide screen, above it on a tall one. */
const ENDING = { beside: { x: -4.1, y: 1.7, back: 1.04, lean: 0 }, above: { x: 0, y: -4.4, back: 1.28, lean: 0.35 } };
const LAMP = { colour: 0xffb45e, reach: 7 };
/** Everybody jumps for joy, some higher than others. */
const CHEER = { hop: 0.26, armsUp: -2.5 };
/** Pip shows off an outfit: beside the panel on a wide screen, above it on a tall one. */
const DRESS = { tall: 4.6, wide: 3.4, lift: 0.75, aside: 1.35, below: 2.1 };
const MENU = { tall: 8.6, wide: 8.2, x: 0.2, y: 1.7, z: -3, aside: 3.1, wideScreen: 1.2 };
/** Indoors the camera leans towards the middle of the room, so less of the dark outside shows. */
const ROOM = { lean: 0.4, z: -0.5, tall: 7.2 };
const ZOOM = { closest: 0.32, furthest: 1.5 };
const FULL_SPEED = 3.2;
/** On skates, long slow pushes instead of quick steps. */
const SKATING_STEPS = 1.3;
const GREETING_DISTANCE = 4.5;
const MOST_LAMPS = 4;
const MOST_TWINKLES = 4;
const FADE_MILLISECONDS = 260;
/** Characters who stand somewhere before they join the elf, by prop kind. */
const CHARACTERS = { Bramble: 'Bramble', Waddles: 'Waddles', SpinningWaddles: 'Waddles', Tansy: 'Tansy', Hoot: 'Hoot', Thistle: 'Thistle', Juniper: 'Juniper', Grub: 'Grub', Nub: 'Nub', Flurry: 'Flurry', Santa: 'Santa', MrsClaus: 'Mrs Claus' };
/** How high up some characters sit. */
const PERCHES = { Hoot: 0.64 };
/** Radians a second. */
const SPINS = 4.2;
/** How high skates lift the elf. */
const SKATE_HEIGHT = 0.06;
/** Things with a fire that can be heard. */
const FIRES = ['Fireplace', 'CouncilFire', 'GreatOven'];
const CAVES = ['tunnels', 'troll-hall'];
const UP = new THREE.Vector3(0, 1, 0);

/** @type {GameView | null} */
let view = null;

export { deviceProfile };

export function start(canvas, touchStick, dotnet, quality) {
  view = new GameView(canvas, touchStick, dotnet, quality);
}

/** Fades to dark, so that .NET can move everybody while nobody is looking. */
export const leaveArea = () => view?.fade(true);
export const enterArea = (area, elf) => view?.enterArea(area, elf);
export const changeScenery = area => view?.changeScenery(area);
export const dress = elf => view?.dressPip(elf);

export function setMode(mode) {
  view?.setMode(mode);
}

/** Moves the guiding star (null hides it) and the twinkles over things to discover. */
export function mark(guide, discoveries) {
  view?.guide.pointTo(guide);
  view?.twinkles.mark(discoveries);
}

/** Where Pip should look while talking. */
export function lookAt(place) {
  view.subject = place;
}

/** Gives the speaker the line's mood and a nod for each few words. */
export function speak(speaker, mood, text) {
  view?.speak(speaker, mood, text);
}

export function stop() {
  view?.dispose();
  view = null;
}

/** Turns an angle towards another by the shortest way round. */
function turnTowards(from, to, share) {
  const difference = Math.atan2(Math.sin(to - from), Math.cos(to - from));
  return from + difference * Math.min(1, share);
}

const towards = (from, to) => Math.atan2(to.x - from.x, to.z - from.z);

class GameView {
  constructor(canvas, touchStick, dotnet, quality) {
    this.canvas = canvas;
    this.dotnet = dotnet;
    this.detail = quality.detail;
    this.hasPowerToSpare = quality.tier === 'high';
    this.stage = new Stage(canvas, quality);
    /** Some players ask their device for less movement and flashing. */
    this.isCalm = matchMedia('(prefers-reduced-motion: reduce)').matches;
    this.zoom = Number(new URLSearchParams(location.search).get('zoom')) || 1;
    this.poses = new PoseClock();
    this.meter = new FrameMeter(pace => this.stage.sharpen(dotnet.invokeMethod('JudgePace', pace)));
    this.stage.renderer.shadowMap.autoUpdate = false;
    this.unshown = 0;
    this.footfalls = 0;
    this.controls = new Controls(canvas, touchStick, (x, y) => this.groundAt(x, y), factor => this.zoomBy(factor));
    this.closeness = 0;
    this.display = 0;
    this.nearness = 0;
    this.soaring = 0;
    this.ending = 0;
    this.mode = 'menu';
    this.subject = null;
    this.speech = { who: null, until: 0 };
    this.addCast(quality);
  }

  addCast({ detail, snowflakes }) {
    const { scene, palette } = this.stage;
    this.friends = {};
    this.guide = new GuideStar(palette, detail);
    this.twinkles = new Twinkles(palette.glow, detail, MOST_TWINKLES);
    this.snowfall = new Snowfall(snowflakes);
    this.lamps = Array.from({ length: MOST_LAMPS }, () => new THREE.PointLight(LAMP.colour, 0, LAMP.reach, 1.6));
    this.lantern = new THREE.PointLight(0xffc87a, 0, 4.5, 1.5);
    scene.add(this.guide.star, this.guide.arrow, this.twinkles.group, this.snowfall.points, ...this.lamps, this.lantern);
  }

  /** Builds the new area behind the fade, then shows it. */
  async enterArea(area, elf) {
    this.stage.renderer.setAnimationLoop(null);
    this.build(area);
    this.stage.goIndoors(Boolean(area.room));
    this.snowfall.points.visible = !area.room;
    this.isIcy = area.isIcy;
    this.dressPip(elf);
    this.placeFriends(area.props);
    this.advance(0);
    this.focus = new THREE.Vector3(this.pose.x, 0, this.pose.z);
    this.facing = this.pose.heading;
    this.pip.root.rotation.y = this.facing;
    Object.values(this.friends).forEach(friend => {
      friend.puppet.root.rotation.y = this.friendHeading(friend);
    });
    surround({ wind: !area.room, fire: area.props.some(prop => FIRES.includes(prop.kind)) });
    this.meter.restart();
    this.setMode(this.mode);
    this.canvas.dataset.area = area.id;
    this.stage.run(elapsed => this.frame(elapsed));
    await this.fade(false);
  }

  build(area) {
    this.place?.dispose();
    this.place = new AreaScene(area, this.stage.palette, this.detail);
    this.stage.scene.add(this.place.group);
    this.stage.renderer.shadowMap.needsUpdate = true;
    this.lamps.forEach((lamp, index) => {
      const at = this.place.lamps[index];
      lamp.intensity = at ? (area.room ? LOOK.indoors : LOOK).lampStrength : 0;
      lamp.color.setHex(LAMP.colour);
      lamp.distance = LAMP.reach;
      lamp.position.copy(at ?? new THREE.Vector3());
    });
  }

  /** Rebuilds only if a thing has changed. Newcomers appear, and everyone else is left where they are. */
  changeScenery(area) {
    const things = ({ props }) => JSON.stringify(props.filter(prop => !CHARACTERS[prop.kind]));
    if (things(area) !== things(this.place.area)) {
      this.build(area);
    }
    area.props.filter(prop => CHARACTERS[prop.kind]).forEach(prop => {
      const friend = this.friendNamed(CHARACTERS[prop.kind]);
      friend.home ??= friend.pose ? null : prop;
    });
  }

  /** Anyone standing in the area. Friends who walk along are placed by the rules each frame. */
  placeFriends(props) {
    Object.values(this.friends).forEach(friend => {
      friend.home = null;
    });
    props.filter(prop => CHARACTERS[prop.kind]).forEach(prop => {
      this.friendNamed(CHARACTERS[prop.kind]).home = prop;
    });
  }

  /** Models each friend the first time they are met. */
  friendNamed(name) {
    if (!this.friends[name]) {
      const puppet = CAST[name](this.stage.palette, this.detail);
      this.stage.scene.add(puppet.root);
      this.friends[name] = { puppet, wave: puppet.wave, home: null, pose: null };
      this.speakers = { ...this.speakers, [name]: puppet };
    }
    return this.friends[name];
  }

  dressPip({ outfit, hasLantern, hasSkates }) {
    if (this.outfit !== outfit) {
      this.pip?.root.traverse(object => object.geometry?.dispose());
      this.pip?.root.removeFromParent();
      this.pip = createPip(this.stage.palette, this.detail, outfit);
      this.stage.scene.add(this.pip.root);
      this.outfit = outfit;
    }
    this.pip.parts.lantern.visible = hasLantern;
    this.lantern.intensity = hasLantern ? 2.2 : 0;
    const onSkates = Boolean(hasSkates && this.isIcy);
    this.pip.parts.skateLeft.visible = onSkates;
    this.pip.parts.skateRight.visible = onSkates;
    this.lift = onSkates ? SKATE_HEIGHT : 0;
    this.speakers = { ...this.speakers, Pip: this.pip };
  }

  async fade(dark) {
    this.canvas.classList.toggle('faded', dark);
    await new Promise(done => setTimeout(done, FADE_MILLISECONDS));
  }

  setMode(mode) {
    this.mode = mode;
    this.canvas.dataset.mode = mode;
    this.controls.enable(mode === 'walk');
    if (mode !== 'talk') {
      this.speech.who = null;
      Object.values(this.speakers ?? {}).forEach(puppet => setMood(puppet, this.place?.flight ? 'Happy' : 'Neutral'));
    }
  }

  speak(speaker, mood, text) {
    this.speech = { who: speaker, until: this.poses.time + Math.min(2.4, 0.5 + text.length * 0.03) };
    if (this.speakers[speaker]) {
      setMood(this.speakers[speaker], mood);
    }
  }

  zoomBy(factor) {
    this.zoom = THREE.MathUtils.clamp(this.zoom * factor, ZOOM.closest, ZOOM.furthest);
  }

  /** The ground point under a place on the screen, or null above the horizon. */
  groundAt(clientX, clientY) {
    const box = this.canvas.getBoundingClientRect();
    const pointer = new THREE.Vector2(((clientX - box.left) / box.width) * 2 - 1, 1 - ((clientY - box.top) / box.height) * 2);
    const caster = new THREE.Raycaster();
    caster.setFromCamera(pointer, this.stage.camera);
    const hit = caster.ray.intersectPlane(new THREE.Plane(UP, 0), new THREE.Vector3());
    return hit && { x: hit.x, z: hit.z };
  }

  /** Asks the rules where everybody is now. */
  advance(elapsed) {
    const { elf, friends } = this.dotnet.invokeMethod('Advance', this.controls.read(elapsed));
    this.pose = elf;
    const { floor } = this.place;
    this.pip.root.position.set(elf.x, floor.heightAt(elf.x, elf.z) + this.lift, elf.z);
    const walking = new Map(friends.map(({ name, pose }) => [this.friendNamed(name), pose]));
    Object.values(this.friends).forEach(friend => {
      friend.pose = walking.get(friend) ?? null;
      const place = friend.pose ?? friend.home;
      friend.puppet.root.visible = Boolean(place);
      if (place) {
        friend.puppet.root.position.set(place.x, floor.heightAt(place.x, place.z) + (PERCHES[place.kind] ?? 0), place.z);
      }
    });
    this.canvas.dataset.pip = `${elf.x.toFixed(2)},${elf.z.toFixed(2)}`;
  }

  /** Behind a panel the world only moves pose by pose, which spares a phone's battery. */
  frame(sinceLast) {
    this.unshown += sinceLast;
    if (this.mode === 'busy' && !this.place.flight && this.unshown < 1 / LOOK.framesPerSecond) {
      return false;
    }
    const elapsed = this.unshown;
    this.unshown = 0;
    this.show(elapsed);
    if (this.mode === 'walk') {
      this.meter.tick(elapsed);
    }
    return true;
  }

  show(elapsed) {
    this.advance(elapsed);
    this.turnPuppets(elapsed);
    this.castShadows(this.animatePuppets(elapsed));
    this.moveCamera(elapsed);
    const { time } = this.poses;
    const walking = this.mode === 'walk';
    this.guide.update(time, this.pip.root.position, walking);
    this.twinkles.update(time, walking);
    this.lantern.position.copy(this.pip.root.position).add(new THREE.Vector3(0.2, 0.6, 0.35));
    if (this.snowfall.points.visible) {
      this.snowfall.update(time, this.focus);
    }
    this.place.update(time);
    this.showFireworks(elapsed);
  }

  /** Shadows are the dearest thing to draw, so they are only drawn again when somebody has moved. */
  castShadows(isNewPose) {
    const isWalking = this.pose.pace > 0 || Object.values(this.friends).some(friend => friend.pose?.pace > 0);
    this.isShadowDue = !this.isShadowDue || this.hasPowerToSpare;
    this.stage.renderer.shadowMap.needsUpdate ||= isNewPose || (isWalking && this.isShadowDue);
  }

  /** The lamp nobody is using lights the snow with each burst. */
  showFireworks(elapsed) {
    const { flight, lamps } = this.place;
    if (!flight) {
      return;
    }
    flight.sparkle(elapsed, this.mode !== 'talk');
    this.stage.darken(this.soaring);
    if (lamps.length < MOST_LAMPS && !this.isCalm) {
      const { at, colour, strength } = flight.fireworks.flash;
      const lamp = this.lamps.at(-1);
      lamp.position.copy(at);
      lamp.color.copy(colour);
      lamp.distance = LOOK.fireworks.flashReach;
      lamp.intensity = LOOK.fireworks.flash * strength;
    }
  }

  turnPuppets(elapsed) {
    if (this.mode === 'talk' && this.subject) {
      this.facing = towards(this.pose, this.subject);
    } else if (this.pose.pace > 0) {
      this.facing = this.pose.heading;
    }
    this.pip.root.rotation.y = turnTowards(this.pip.root.rotation.y, this.facing, elapsed * 12);
    Object.values(this.friends).forEach(friend => {
      const { root } = friend.puppet;
      root.rotation.y = turnTowards(root.rotation.y, this.friendHeading(friend), elapsed * (friend.pose ? 8 : friend.home?.kind === 'SpinningWaddles' ? 60 : 3));
    });
  }

  friendHeading({ pose, home }) {
    if (pose) {
      return pose.heading;
    }
    if (!home) {
      return 0;
    }
    if (home.kind === 'SpinningWaddles') {
      return this.poses.time * SPINS;
    }
    const near = this.mode !== 'menu' && this.mode !== 'dress' && Math.hypot(this.pose.x - home.x, this.pose.z - home.z) < GREETING_DISTANCE;
    return near ? towards(home, this.pose) : (home.turnDegrees * Math.PI) / 180;
  }

  /** True when everybody has taken up a new pose. */
  animatePuppets(elapsed) {
    const step = this.poses.tick(elapsed);
    if (step === 0) {
      return false;
    }
    const { time } = this.poses;
    for (const [name, puppet] of Object.entries(this.speakers)) {
      const speaking = name === this.speech.who && time < this.speech.until;
      puppet.nod = speaking ? Math.abs(Math.sin(time * 9)) * 0.13 : 0;
    }
    this.pip.animate(time, step, this.pose.pace, this.pose.pace * (this.lift ? SKATING_STEPS : FULL_SPEED));
    this.soundFootsteps();
    Object.values(this.friends).filter(friend => friend.puppet.root.visible).forEach((friend, index) => {
      const pace = friend.pose?.pace ?? 0;
      friend.puppet.wave = friend.pose ? () => -0.4 : friend.wave;
      friend.puppet.animate(time + 1.3 * (index + 1), step, pace, pace * FULL_SPEED);
    });
    this.place.pose(time, step);
    if (this.place.flight && this.mode !== 'talk') {
      this.cheer(time);
    }
    return true;
  }

  /** A foot lands each time the legs are furthest apart. */
  soundFootsteps() {
    const footfalls = Math.floor(this.pip.cycle / Math.PI + 0.5);
    if (footfalls !== this.footfalls && this.pose.pace > 0) {
      footstep(this.ground());
    }
    this.footfalls = footfalls;
  }

  ground() {
    const { room, id } = this.place.area;
    if (room) {
      return CAVES.includes(id) ? 'stone' : 'wood';
    }
    return this.lift ? 'ice' : 'snow';
  }

  /** Hopping with both arms in the air. */
  cheer(time) {
    const crowd = [this.pip, ...Object.values(this.friends).map(friend => friend.puppet)];
    crowd.forEach(({ frame, parts }, index) => {
      frame.position.y += Math.abs(Math.sin(time * 4.6 + index * 1.7)) * CHEER.hop;
      parts.armLeft.rotation.x = CHEER.armsUp + Math.sin(time * 9 + index) * 0.25;
      parts.armRight.rotation.x = CHEER.armsUp - Math.sin(time * 9 + index) * 0.25;
    });
  }

  moveCamera(elapsed) {
    const share = 1 - Math.exp(-elapsed * PLAY.follow);
    this.focus.x += (this.pose.x - this.focus.x) * share;
    this.focus.z += (this.pose.z - this.focus.z) * share;
    const easing = 1 - Math.exp(-elapsed * 2.6);
    this.closeness += (Number(!['menu', 'dress'].includes(this.mode)) - this.closeness) * easing;
    this.nearness += (Number(this.mode === 'talk') - this.nearness) * easing;
    this.display += (Number(this.mode === 'dress') - this.display) * easing;
    const shot = this.menuShot();
    this.blend(shot, this.dressingShot(), this.display);
    this.blend(shot, this.walkingShot(), this.closeness);
    this.blend(shot, this.talkingShot(), this.nearness);
    this.followFlight(shot, easing);
    this.stage.lookAt(shot.target, shot.distance, PITCH);
  }

  blend(shot, other, share) {
    shot.target.lerp(other.target, share);
    shot.distance = THREE.MathUtils.lerp(shot.distance, other.distance, share);
  }

  /** On a wide screen the scene sits to the right, leaving the left for the title and menu. */
  menuShot() {
    const drift = Math.sin(this.poses.time * 0.12) * 0.9;
    const aside = this.stage.camera.aspect > MENU.wideScreen ? MENU.aside : 0;
    return { target: new THREE.Vector3(MENU.x + drift - aside, MENU.y, MENU.z), distance: this.stage.distanceToFit(MENU.wide, MENU.tall) };
  }

  dressingShot() {
    const isWide = this.stage.camera.aspect > MENU.wideScreen;
    const target = new THREE.Vector3(this.pose.x - (isWide ? DRESS.aside : 0), DRESS.lift, this.pose.z + (isWide ? 0 : DRESS.below));
    return { target, distance: this.stage.distanceToFit(DRESS.wide, DRESS.tall) };
  }

  walkingShot() {
    const { room } = this.place.area;
    const ahead = PLAY.ahead * THREE.MathUtils.smoothstep(this.zoom, ZOOM.closest, 1);
    const target = new THREE.Vector3(this.focus.x, PLAY.lift, this.focus.z + ahead);
    if (room) {
      target.lerp(new THREE.Vector3(0, PLAY.lift, ROOM.z), ROOM.lean * Math.min(1, this.zoom));
    }
    return { target, distance: this.stage.distanceToFit(PLAY.wide, room ? ROOM.tall : PLAY.tall) * this.zoom };
  }

  /** Midway between Pip and whoever or whatever is being talked to, kept in the upper part of the screen above the words. */
  talkingShot() {
    const other = this.subject ?? this.focus;
    const middle = new THREE.Vector3((this.focus.x + other.x) / 2, TALK.lift, (this.focus.z + other.z) / 2 + TALK.ahead);
    return { target: middle, distance: this.stage.distanceToFit(TALK.wide, TALK.tall) };
  }

  /** Eases out to the whole sky once the sleigh is away. */
  followFlight(shot, easing) {
    if (!this.place.flight) {
      this.soaring = 0;
      this.ending = 0;
      return;
    }
    this.ending += (Number(this.mode !== 'talk') - this.ending) * easing;
    this.soaring += (1 - this.soaring) * easing;
    this.blend(shot, this.flightShot(), this.soaring * this.closeness);
  }

  flightShot() {
    const { x } = this.place.flight.group.position;
    const isWide = this.stage.camera.aspect > MENU.wideScreen;
    const over = isWide ? ENDING.beside : ENDING.above;
    const target = new THREE.Vector3(x * (FLIGHT.lean + over.lean * this.ending) + over.x * this.ending, FLIGHT.y + over.y * this.ending, 0);
    const back = THREE.MathUtils.lerp(1, over.back, this.ending);
    return { target, distance: this.stage.distanceToFit(FLIGHT.wide, FLIGHT.tall) * back };
  }

  dispose() {
    this.controls.dispose();
    this.stage.dispose();
  }
}
