// Lets arrow keys and a gamepad drive the on-screen buttons. The last [data-menu] on the page is the one in charge.
// Buttons marked data-first get the first focus, data-back answers Escape or B, data-act answers E or A, data-pause Start.
const ARROWS = { ArrowUp: [0, -1], ArrowDown: [0, 1], ArrowLeft: [-1, 0], ArrowRight: [1, 0] };
const BUTTONS = { a: 0, b: 1, y: 3, start: 9, up: 12, down: 13, left: 14, right: 15 };
const CONTROLS = 'button:not([disabled]), input';
const STICK_PUSH = 0.6;

let started = false;

export function start() {
  if (started) {
    return;
  }
  started = true;
  window.addEventListener('keydown', keyDown);
  window.addEventListener('pointerdown', () => pointWithButtons(false));
  new MutationObserver(focusNewMenu).observe(document.getElementById('app'), { childList: true, subtree: true });
  focusNewMenu();
  requestAnimationFrame(watchGamepad);
}

/** Browsers do not count a gamepad as a keyboard, so they would hide the ring that shows where it is. */
const pointWithButtons = byButtons => document.documentElement.classList.toggle('by-buttons', byButtons);
const menu = () => [...document.querySelectorAll('[data-menu]')].at(-1);
const press = selector => (menu() ?? document).querySelector(selector)?.click();

function focusNewMenu() {
  const current = menu();
  if (current && !current.contains(document.activeElement)) {
    const first = current.matches(CONTROLS) ? current : current.querySelector('[data-first]') ?? current.querySelector(CONTROLS);
    first?.focus({ preventScroll: true });
  }
}

function keyDown(event) {
  const typing = event.target.matches?.('input:not([type=range]):not([type=checkbox])');
  if (event.code === 'Escape') {
    press(menu() ? '[data-back]' : '[data-pause]');
  } else if (!menu() && ['KeyE', 'Enter', 'Space'].includes(event.code) && !event.repeat) {
    event.preventDefault();
    press('[data-act]');
  } else if (steers(event.target, event.code)) {
    event.preventDefault();
    press(`[data-steer=${event.code.slice('Arrow'.length).toLowerCase()}]`);
  } else if (menu() && ARROWS[event.code] && !typing) {
    moveOrSlide(event);
  }
}

/** Among steering buttons, an arrow key pushes that way at once. Tab still leaves them. */
const steers = (target, key) => ARROWS[key] && target.matches?.('[data-steer]');

function moveOrSlide(event) {
  const sliding = event.target.matches?.('input[type=range]') && ARROWS[event.code][0] !== 0;
  if (!sliding) {
    event.preventDefault();
    moveFocus(ARROWS[event.code]);
  }
}

const centre = element => {
  const box = element.getBoundingClientRect();
  return { x: box.left + box.width / 2, y: box.top + box.height / 2 };
};

/** Focuses the nearest control in that direction; drifting sideways counts against it. */
function moveFocus([right, down]) {
  const from = centre(document.activeElement);
  const nearest = [...(menu()?.querySelectorAll(CONTROLS) ?? [])]
    .filter(control => control !== document.activeElement)
    .map(control => {
      const { x, y } = centre(control);
      const ahead = (x - from.x) * right + (y - from.y) * down;
      const aside = Math.abs((x - from.x) * down) + Math.abs((y - from.y) * right);
      return { control, ahead, cost: ahead + aside * 2 };
    })
    .filter(candidate => candidate.ahead > 4)
    .sort((a, b) => a.cost - b.cost)[0];
  nearest?.control.focus();
}

function slide(control, right) {
  control[right > 0 ? 'stepUp' : 'stepDown']();
  control.dispatchEvent(new Event('input', { bubbles: true }));
  control.dispatchEvent(new Event('change', { bubbles: true }));
}

let held = new Set();

function pushedOn(pad) {
  const pushed = new Set(Object.keys(BUTTONS).filter(name => pad.buttons[BUTTONS[name]]?.pressed));
  const [x, y] = pad.axes;
  [['left', x < -STICK_PUSH], ['right', x > STICK_PUSH], ['up', y < -STICK_PUSH], ['down', y > STICK_PUSH]]
    .filter(([, isPushed]) => isPushed).forEach(([name]) => pushed.add(name));
  return pushed;
}

function watchGamepad() {
  const pad = [...navigator.getGamepads()].find(candidate => candidate?.connected && candidate.mapping === 'standard');
  const pushed = pad ? pushedOn(pad) : new Set();
  [...pushed].filter(name => !held.has(name)).forEach(gamepadPressed);
  held = pushed;
  requestAnimationFrame(watchGamepad);
}

const ACTIONS = {
  a: () => (menu() ? document.activeElement?.click() : press('[data-act]')),
  b: () => menu() && press('[data-back]'),
  y: () => !menu() && press('[data-clues]'),
  start: () => press(menu() ? '[data-back]' : '[data-pause]'),
  up: () => menu() && moveFocus([0, -1]),
  down: () => menu() && moveFocus([0, 1]),
  left: () => menu() && sideways(-1),
  right: () => menu() && sideways(1),
};

function gamepadPressed(name) {
  pointWithButtons(true);
  ACTIONS[name]();
}

function sideways(right) {
  if (document.activeElement?.matches('input[type=range]')) {
    slide(document.activeElement, right);
  } else {
    moveFocus([right, 0]);
  }
}
