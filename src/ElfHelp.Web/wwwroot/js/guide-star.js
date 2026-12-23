// A glowing star that floats over the next thing to do, and a small arrow at Pip's feet when it is far off.
import * as THREE from '../lib/three.module.min.js';
import { ClayBuilder } from './clay-builder.js';

const GOLD = 0xffd257;
const ARROW_FROM = 3.6;

export class GuideStar {
  constructor(palette, detail) {
    this.star = this.model(palette, detail, clay => {
      for (let point = 0; point < 5; point++) {
        const angle = (point / 5) * Math.PI * 2 + Math.PI / 2;
        clay.worm([[0, 0, 0], [Math.cos(angle) * 0.3, Math.sin(angle) * 0.3, 0]], [0.13, 0.035], GOLD);
      }
      clay.ball([0, 0, 0], [0.16, 0.16, 0.1], GOLD);
    });
    this.arrow = this.model(palette, detail, clay => {
      clay.turned([[0, 0], [0.14, 0], [0.14, 0.03], [0, 0.46]], GOLD, { rot: [Math.PI / 2, 0, 0], scale: [1, 1, 0.45], lump: 0 });
    });
    this.place = null;
  }

  model(palette, detail, build) {
    const builder = new ClayBuilder(detail);
    build(builder);
    const mesh = builder.mesh(palette.glow);
    mesh.castShadow = false;
    mesh.visible = false;
    return mesh;
  }

  /** @param {{ x: number, z: number, height: number } | null} place */
  pointTo(place) {
    this.place = place;
  }

  update(time, elf, shown) {
    this.star.visible = Boolean(shown && this.place);
    this.arrow.visible = this.star.visible && Math.hypot(this.place.x - elf.x, this.place.z - elf.z) > ARROW_FROM;
    if (!this.star.visible) {
      return;
    }
    this.star.position.set(this.place.x, this.place.height + Math.sin(time * 2.4) * 0.08, this.place.z);
    this.star.rotation.y = Math.sin(time * 1.3) * 0.7;
    const angle = Math.atan2(this.place.x - elf.x, this.place.z - elf.z);
    const reach = 0.72 + Math.sin(time * 5) * 0.05;
    this.arrow.position.set(elf.x + Math.sin(angle) * reach, elf.y + 0.14, elf.z + Math.cos(angle) * reach);
    this.arrow.rotation.y = angle;
  }
}

/** Small twinkles over things that might be worth a look. */
export class Twinkles {
  constructor(material, detail, count) {
    this.places = [];
    this.group = new THREE.Group();
    for (let index = 0; index < count; index++) {
      const clay = new ClayBuilder(detail);
      clay.worm([[0, -0.17, 0], [0, 0, 0], [0, 0.17, 0]], [0.004, 0.035, 0.004], 0xffffff, { lump: 0 });
      clay.worm([[-0.12, 0, 0], [0, 0, 0], [0.12, 0, 0]], [0.004, 0.035, 0.004], 0xffffff, { lump: 0 });
      const twinkle = clay.mesh(material);
      twinkle.castShadow = false;
      this.group.add(twinkle);
    }
  }

  /** @param {{ x: number, z: number, height: number }[]} places */
  mark(places) {
    this.places = places;
  }

  update(time, shown) {
    this.group.children.forEach((twinkle, index) => {
      const place = this.places[index];
      twinkle.visible = Boolean(shown && place);
      if (twinkle.visible) {
        twinkle.position.set(place.x, place.height + Math.sin(time * 1.6 + index) * 0.05, place.z);
        twinkle.scale.setScalar(0.65 + Math.sin(time * 4 + index * 2) * 0.45);
        twinkle.rotation.z = time * 0.6;
      }
    });
  }
}
