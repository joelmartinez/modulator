// Animation: keyframe tracks on top of modulation.
//
// A track is a function of time, the same shape as every modulation source:
// it answers "what is the value at time t?" A track's keyframes each carry a
// time in seconds, a value, and the easing that governs the segment leaving
// that keyframe toward the next one. The formulas match the C#
// implementation exactly; both are verified against the shared fixture in
// tests-shared/animation-parity.json. See docs/animation.md at the repo root.

export const Easing = Object.freeze({
  Linear: 'linear',
  EaseIn: 'easeIn',
  EaseOut: 'easeOut',
  EaseInOut: 'easeInOut',
  Step: 'step'
});

const EASING_NAMES = new Set(Object.values(Easing));

export function applyEasing(easing, u) {
  switch (easing) {
    case Easing.Linear: return u;
    case Easing.EaseIn: return u * u;
    case Easing.EaseOut: return 1 - ((1 - u) * (1 - u));
    case Easing.EaseInOut: return u * u * (3 - (2 * u));
    case Easing.Step: return 0;
    default: throw new RangeError(`Unknown easing: ${easing}`);
  }
}

function validateKeyframes(keyframes) {
  if (!Array.isArray(keyframes) || keyframes.length === 0) {
    throw new TypeError('A track needs at least one keyframe.');
  }

  for (let i = 0; i < keyframes.length; i += 1) {
    const frame = keyframes[i];
    if (!Number.isFinite(frame.time) || !EASING_NAMES.has(frame.easing ?? Easing.Linear)) {
      throw new TypeError(`Invalid keyframe at index ${i}.`);
    }

    if (i > 0 && frame.time <= keyframes[i - 1].time) {
      throw new TypeError('Keyframe times must be strictly increasing.');
    }
  }
}

function evaluateScalarFrames(frames, time, readValue) {
  const first = frames[0];
  const last = frames[frames.length - 1];
  if (time <= first.time) {
    return readValue(first);
  }

  if (time >= last.time) {
    return readValue(last);
  }

  for (let i = 0; i < frames.length - 1; i += 1) {
    const a = frames[i];
    const b = frames[i + 1];
    if (time >= a.time && time < b.time) {
      const u = (time - a.time) / (b.time - a.time);
      const eased = applyEasing(a.easing ?? Easing.Linear, u);
      return readValue(a) + ((readValue(b) - readValue(a)) * eased);
    }
  }

  return readValue(last);
}

/**
 * An animated scalar value expressed as keyframes evaluated over time.
 * Keyframes: [{ time, value, easing? }] with strictly increasing times.
 */
export class KeyframeTrack {
  constructor(keyframes) {
    validateKeyframes(keyframes);
    this.keyframes = keyframes.map((frame) => ({
      time: frame.time,
      value: frame.value,
      easing: frame.easing ?? Easing.Linear
    }));
  }

  get duration() {
    return this.keyframes[this.keyframes.length - 1].time;
  }

  evaluate(time) {
    return evaluateScalarFrames(this.keyframes, time, (frame) => frame.value);
  }

  // Source-shaped alias: a track answers getValue(time) like any source.
  getValue(time) {
    return this.evaluate(time);
  }
}

/**
 * An animated 3-component value. Keyframes:
 * [{ time, value: [x, y, z], easing? }] with strictly increasing times.
 */
export class Vec3Track {
  constructor(keyframes) {
    validateKeyframes(keyframes);
    this.keyframes = keyframes.map((frame) => ({
      time: frame.time,
      value: [...frame.value],
      easing: frame.easing ?? Easing.Linear
    }));
  }

  evaluate(time) {
    return [0, 1, 2].map((component) =>
      evaluateScalarFrames(this.keyframes, time, (frame) => frame.value[component]));
  }

  getValue(time) {
    return this.evaluate(time);
  }
}

/**
 * A camera whose position is a Vec3Track and whose orientation is two
 * scalar tracks (yaw and pitch, degrees). Convention: yaw 0 looks along
 * -Z, positive yaw turns toward +X, positive pitch looks up; the
 * direction is (cos(pitch)·sin(yaw), sin(pitch), -cos(pitch)·cos(yaw)).
 */
export class CameraRig {
  constructor({ position, yaw, pitch }) {
    this.position = position;
    this.yaw = yaw;
    this.pitch = pitch;
  }

  getPose(time) {
    const yawDegrees = this.yaw.evaluate(time);
    const pitchDegrees = this.pitch.evaluate(time);
    const yaw = (yawDegrees * Math.PI) / 180;
    const pitch = (pitchDegrees * Math.PI) / 180;
    return {
      position: this.position.evaluate(time),
      yawDegrees,
      pitchDegrees,
      direction: [
        Math.cos(pitch) * Math.sin(yaw),
        Math.sin(pitch),
        -Math.cos(pitch) * Math.cos(yaw)
      ]
    };
  }
}
