// Parity tests: the TypeScript and C# animation implementations evaluate
// the same definitions to the same values. Definitions, sample times, and
// expected values live in the shared fixture
// tests-shared/animation-parity.json at the repo root; its expected values
// were produced by an independent reference calculation. The C# suite
// asserts against the same fixture.
//
// Run with: node --test tests/animation.test.mjs
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join } from 'node:path';

import { KeyframeTrack, Vec3Track, CameraRig } from '../src/Animation.js';

const here = dirname(fileURLToPath(import.meta.url));
const fixture = JSON.parse(
  readFileSync(join(here, '..', '..', 'tests-shared', 'animation-parity.json'), 'utf8'));

const EPS = 1e-9;

function close(actual, expected, label) {
  assert.ok(
    Math.abs(actual - expected) <= EPS,
    `${label}: expected ${expected}, got ${actual}`);
}

test('parity fixture: scalar track matches expected values', () => {
  const track = new KeyframeTrack(fixture.scalarTrack.keyframes);
  for (const sample of fixture.samples) {
    close(track.evaluate(sample.time), sample.scalar, `scalar @ ${sample.time}`);
  }
});

test('parity fixture: camera rig matches expected values', () => {
  const rig = new CameraRig({
    position: new Vec3Track(fixture.positionTrack.keyframes),
    yaw: new KeyframeTrack(fixture.yawTrack.keyframes),
    pitch: new KeyframeTrack(fixture.pitchTrack.keyframes)
  });

  for (const sample of fixture.samples) {
    const pose = rig.getPose(sample.time);
    for (let i = 0; i < 3; i += 1) {
      close(pose.position[i], sample.position[i], `position[${i}] @ ${sample.time}`);
      close(pose.direction[i], sample.direction[i], `direction[${i}] @ ${sample.time}`);
    }

    close(pose.yawDegrees, sample.yaw, `yaw @ ${sample.time}`);
    close(pose.pitchDegrees, sample.pitch, `pitch @ ${sample.time}`);
  }
});

test('constructor rejects empty and unordered keyframes', () => {
  assert.throws(() => new KeyframeTrack([]), TypeError);
  assert.throws(
    () => new KeyframeTrack([{ time: 1, value: 0 }, { time: 1, value: 1 }]),
    TypeError);
});

test('single keyframe is constant', () => {
  const track = new KeyframeTrack([{ time: 2, value: 4.5 }]);
  close(track.evaluate(0), 4.5, 'before');
  close(track.evaluate(99), 4.5, 'after');
});
