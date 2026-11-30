import {
  ModulationSystem,
  Modulator,
  ModulationBinding,
  clamp,
  createFrameContext,
  createPhotonicFrameContext,
  distance3D,
  lerp,
  normalizeToUnit,
  readPath
} from './ModulationSystem.js';

import {
  Easing,
  applyEasing,
  KeyframeTrack,
  Vec3Track,
  CameraRig
} from './Animation.js';

const Modulation = {
  ModulationSystem,
  Modulator,
  ModulationBinding,
  clamp,
  createFrameContext,
  createPhotonicFrameContext,
  distance3D,
  lerp,
  normalizeToUnit,
  readPath
};

export {
  Modulation,
  ModulationSystem,
  Modulator,
  ModulationBinding,
  clamp,
  createFrameContext,
  createPhotonicFrameContext,
  distance3D,
  lerp,
  normalizeToUnit,
  readPath,
  Easing,
  applyEasing,
  KeyframeTrack,
  Vec3Track,
  CameraRig
};
