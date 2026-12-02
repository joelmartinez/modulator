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

## Finite state machines (roadmap)

Animation becomes behaviour when something decides which track plays, and when it changes. That decision layer is a finite state machine, and it belongs in this library rather than in each host: the first consumer that needed one (the gaze cycle below) had to hand-roll it.

The shape: a machine is a set of named states. Each state owns the tracks and bindings that run while the machine is in it. A transition names its target state and the condition that fires it. Conditions are evaluated against the modulation system's own clock and signals — a hold expiring, a track reaching its end, a context value crossing a threshold — so a machine never keeps its own time. Entering a state starts its tracks at the machine's current time; leaving a state stops or releases them by that state's rule. The machine's current state is itself published as a context modulator, so other sources can modulate on it, the way a host today publishes a signal by hand.

First worked use case — the robot arm's gaze cycle (the Tyto arm simulation, 2026-12-02): three states, idle, moving, and holding. A target request takes idle to moving; the moving state's two keyframe tracks (shoulder and elbow, easeInOut) run the arm; arrival fires the transition to holding; the hold is a 2.4-second dwell timed by the system clock, and its expiry fires the transition back to moving with the next target in the cycle. In the shipped build the tracks, the clock, and the published active-target signal are already this library's; only the state logic is the host's plain code. The machine primitive absorbs exactly that logic, unchanged in shape.

Status: roadmap, directed 2026-12-02 alongside this animation layer — animation states driving transitions is one direction, not two. Not yet built in either implementation.

## Parity

The C# and TypeScript implementations evaluate the same definitions to the same values. The shared fixture at `tests-shared/animation-parity.json` holds track definitions, sample times, and expected values produced by an independent reference calculation; both test suites assert against it, so a drift in either implementation fails its own suite.

## Deliberately not here yet

Looping and ping-pong playback, keyframe editing tools, and serialization formats beyond the plain definition objects the constructors already accept. A host that needs looping wraps evaluation time before calling the track.
