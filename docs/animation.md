# Animation: keyframe tracks on top of modulation

Modulator's sources are functions of time: a source answers "what is the value at time *t*?" Animation is the same shape with authored data instead of a waveform. The animation layer therefore adds no new engine. A keyframe track is one more modulation source — it implements the same interface as the oscillators, so a track can be modulated, summed, and bound anywhere an oscillator can.

## Keyframe tracks

A track is a list of keyframes. Each keyframe carries a time in seconds, a value, and the easing that governs the segment *leaving* that keyframe toward the next one.

Evaluation at time *t*:

- At or before the first keyframe, the value is the first keyframe's value.
- At or after the last keyframe, the value is the last keyframe's value.
- Inside a segment from keyframe A (time *t0*, value *v0*) to keyframe B (time *t1*, value *v1*): progress *u* = (*t* − *t0*) / (*t1* − *t0*), eased by A's easing, and the value is *v0* + (*v1* − *v0*) × eased(*u*).

Easings (identical in both implementations):

| Name | eased(u) |
| --- | --- |
| `linear` | u |
| `easeIn` | u² |
| `easeOut` | 1 − (1 − u)² |
| `easeInOut` | u² × (3 − 2u) |
| `step` | 0 (the value holds at v0 until the next keyframe) |

A track with a single keyframe is a constant. Keyframes must be in strictly increasing time order; both implementations reject a track that is not.

## Vector tracks and the camera rig

A vector track carries one 3-component value per keyframe (the same times and easings) and evaluates each component with the scalar rule. On top of the two track kinds sits the first consumer, a camera rig: a vector track for position and scalar tracks for yaw and pitch, in degrees. Evaluating the rig returns the position, the yaw and pitch, and the look direction, with this convention: yaw 0 looks along −Z, positive yaw turns toward +X, positive pitch looks up, and the direction is (cos(pitch)·sin(yaw), sin(pitch), −cos(pitch)·cos(yaw)) with the angles converted to radians.

## Parity

The C# and TypeScript implementations evaluate the same definitions to the same values. The shared fixture at `tests-shared/animation-parity.json` holds track definitions, sample times, and expected values produced by an independent reference calculation; both test suites assert against it, so a drift in either implementation fails its own suite.

## Deliberately not here yet

Looping and ping-pong playback, keyframe editing tools, and serialization formats beyond the plain definition objects the constructors already accept. A host that needs looping wraps evaluation time before calling the track.
