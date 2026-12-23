// Counts how many frames a second the device manages, so that the rules can decide how sharp a picture it can afford.
const SECONDS = 2;

export class FrameMeter {
  /** @param {(framesPerSecond: number) => void} report */
  constructor(report) {
    this.report = report;
    this.restart();
  }

  restart() {
    this.frames = 0;
    this.seconds = 0;
  }

  tick(elapsed) {
    this.frames++;
    this.seconds += elapsed;
    if (this.seconds >= SECONDS) {
      const pace = this.frames / this.seconds;
      this.restart();
      this.report(pace);
    }
  }
}
