// Reads the keyboard, touch stick, gamepad and taps. It only reports what is pushed; the rules (dead zones, which control
// wins, where the elf may walk) are in C#.
const KEYS = {
  ArrowUp: [0, -1], KeyW: [0, -1], ArrowDown: [0, 1], KeyS: [0, 1],
  ArrowLeft: [-1, 0], KeyA: [-1, 0], ArrowRight: [1, 0], KeyD: [1, 0],
};
const DPAD = { 12: [0, -1], 13: [0, 1], 14: [-1, 0], 15: [1, 0] };
const DRAG_REPEAT_PIXELS = 6;

const total = pushes => pushes.reduce((sum, [x, z]) => ({ x: sum.x + x, z: sum.z + z }), { x: 0, z: 0 });

export class Controls {
  /**
   * @param {HTMLCanvasElement} canvas  @param {HTMLElement} stick
   * @param {(x: number, y: number) => { x: number, z: number } | null} groundAt
   * @param {(factor: number) => void} zoomBy
   */
  constructor(canvas, stick, groundAt, zoomBy) {
    this.canvas = canvas;
    this.stick = stick;
    this.groundAt = groundAt;
    this.zoomBy = zoomBy;
    this.pressed = new Set();
    this.fingers = new Map();
    this.touchStick = { x: 0, z: 0 };
    this.walkTarget = null;
    this.enabled = false;
    this.listening = new AbortController();
    this.listen();
  }

  listen() {
    const signal = this.listening.signal;
    window.addEventListener('keydown', event => this.keyDown(event), { signal });
    window.addEventListener('keyup', event => this.pressed.delete(event.code), { signal });
    window.addEventListener('blur', () => this.pressed.clear(), { signal });
    this.canvas.addEventListener('pointerdown', event => this.pointerDown(event), { signal });
    this.canvas.addEventListener('pointermove', event => this.pointerMove(event), { signal });
    for (const ending of ['pointerup', 'pointercancel']) {
      this.canvas.addEventListener(ending, event => this.fingers.delete(event.pointerId), { signal });
      this.stick.addEventListener(ending, () => this.moveStick(null), { signal });
    }
    this.canvas.addEventListener('wheel', event => {
      event.preventDefault();
      this.zoomBy(Math.exp(event.deltaY * 0.001));
    }, { signal, passive: false });
    this.stick.addEventListener('pointerdown', event => {
      this.stick.setPointerCapture(event.pointerId);
      this.moveStick(event);
    }, { signal });
    this.stick.addEventListener('pointermove', event => {
      if (this.stick.hasPointerCapture(event.pointerId)) {
        this.moveStick(event);
      }
    }, { signal });
  }

  enable(enabled) {
    this.enabled = enabled;
    this.pressed.clear();
    this.fingers.clear();
    this.walkTarget = null;
    this.moveStick(null);
  }

  keyDown(event) {
    if (this.enabled && KEYS[event.code] && !event.ctrlKey && !event.metaKey && !event.altKey) {
      this.pressed.add(event.code);
      event.preventDefault();
    }
  }

  pointerDown(event) {
    if (!this.enabled) {
      return;
    }
    this.canvas.focus({ preventScroll: true });
    this.canvas.setPointerCapture(event.pointerId);
    this.fingers.set(event.pointerId, { x: event.clientX, y: event.clientY });
    if (this.fingers.size === 1) {
      this.walkTarget = this.groundAt(event.clientX, event.clientY) ?? this.walkTarget;
    }
  }

  pointerMove(event) {
    const before = this.fingers.get(event.pointerId);
    if (!before) {
      return;
    }
    const now = { x: event.clientX, y: event.clientY };
    if (this.fingers.size === 2) {
      const other = [...this.fingers].find(([id]) => id !== event.pointerId)[1];
      const gap = point => Math.max(1, Math.hypot(point.x - other.x, point.y - other.y));
      this.zoomBy(gap(before) / gap(now));
    } else if (Math.hypot(now.x - before.x, now.y - before.y) < DRAG_REPEAT_PIXELS) {
      return;
    } else {
      this.walkTarget = this.groundAt(now.x, now.y) ?? this.walkTarget;
    }
    this.fingers.set(event.pointerId, now);
  }

  moveStick(event) {
    const box = this.stick.getBoundingClientRect();
    const reach = box.width / 2;
    const x = event ? (event.clientX - box.left - reach) / reach : 0;
    const z = event ? (event.clientY - box.top - reach) / reach : 0;
    const limit = Math.max(1, Math.hypot(x, z));
    this.touchStick = { x: x / limit, z: z / limit };
    this.stick.firstElementChild.style.transform = `translate(${this.touchStick.x * reach * 0.6}px, ${this.touchStick.z * reach * 0.6}px)`;
  }

  gamepad() {
    const pad = [...navigator.getGamepads()].find(candidate => candidate?.connected && candidate.mapping === 'standard');
    if (!pad) {
      return { x: 0, z: 0 };
    }
    const dpad = total(Object.entries(DPAD).filter(([button]) => pad.buttons[button]?.pressed).map(([, push]) => push));
    return { x: pad.axes[0] + dpad.x, z: pad.axes[1] + dpad.z };
  }

  read(elapsedSeconds) {
    return {
      elapsedSeconds,
      keyboard: total([...this.pressed].map(code => KEYS[code])),
      touchStick: this.touchStick,
      gamepad: this.enabled ? this.gamepad() : { x: 0, z: 0 },
      walkTarget: this.walkTarget,
    };
  }

  dispose() {
    this.listening.abort();
  }
}
