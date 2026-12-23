// The usual limbs of a two-legged character, so each one's file only describes what makes it special.

/** @typedef {{ hip: [number, number], thick: number, colour: number, foot: number, footSize: [number, number, number] }} LegSpec */

export function addLegs(puppet, { hip: [across, height], thick, colour, foot, footSize }) {
  for (const [name, side] of [['legLeft', 1], ['legRight', -1]]) {
    puppet.part(name, [side * across, height, 0], clay => {
      clay.worm([[0, 0, 0], [0, -height + footSize[1], 0]], [thick, thick * 0.92], colour);
      clay.ball([0, -height + footSize[1] * 0.95, footSize[2] * 0.35], footSize, foot);
    });
  }
}

/** Arms that hang from the shoulder with a cuff and a mitten; `extras` adds things held in a hand. */
export function addArms(puppet, { shoulder: [across, height], reach, thick, colour, cuff, hand, extras }) {
  for (const [name, side] of [['armLeft', 1], ['armRight', -1]]) {
    puppet.part(name, [side * across, height, 0.02], clay => {
      const wrist = [side * reach * 0.42, -reach * 0.8, reach * 0.24];
      clay.worm([[0, 0, 0], [side * reach * 0.34, -reach * 0.36, reach * 0.06], wrist], [thick, thick * 0.95, thick * 0.9], colour);
      if (cuff !== undefined) {
        clay.ring(wrist, thick * 0.78, thick * 0.42, cuff, { rot: [Math.PI / 2 + 0.3, side * 0.2, 0] });
      }
      clay.ball([wrist[0], wrist[1] - thick * 0.95, wrist[2] + thick * 0.2], [thick * 0.92, thick, thick * 0.92], hand);
      clay.ball([wrist[0] - side * thick * 0.7, wrist[1] - thick * 0.7, wrist[2] + thick * 0.75], [thick * 0.36, thick * 0.5, thick * 0.36], hand);
      extras?.(clay, side, wrist);
    });
  }
}

export function addCheeks(clay, x, y, surface, size, colour) {
  for (const side of [1, -1]) {
    clay.ball([side * x, y, surface(x, y) - size * 0.12], [size, size * 0.72, size * 0.35], colour, { rot: [0, side * 0.6, 0] });
  }
}
