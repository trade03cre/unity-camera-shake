# unity-camera-shake

Curve-driven additive camera shake for Unity. Define a reusable `ShakeProfile`
asset as a stack of `ShakeCurve` components and play it from gameplay code
without hand-rolling camera jitter.

Targets Unity 2021.3 LTS and newer. No dependencies beyond built-in
`UnityEngine` modules.

## Why

Random `Random.insideUnitSphere` jitter is hard to art-direct and tends to keep
running longer than intended. This package describes shake as normalized
amplitude curves over lifetime, so hits, explosions, and recoil share one
additive, time-bounded system that designers can author as assets.

## Install

Copy `Assets/CameraShake/` into your Unity project, or add the repository folder
to `Packages/manifest.json` as a local file dependency.

## Usage

1. Create an asset: **Assets > Create > Camera Shake > Shake Profile**.
2. Add one or more curves. Each curve has an amplitude `AnimationCurve`
   normalized over its `duration`, a `frequency` in cycles per second, and
   `translation` (meters) / `rotation` (degrees) amplitudes.
3. Add `CameraShake` to the camera (or a parent pivot) and assign the profile as
   its default, or pass one explicitly:

```csharp
using CameraShake;
using UnityEngine;

public class HitFeedback : MonoBehaviour
{
    [SerializeField] CameraShake cameraShake;
    [SerializeField] ShakeProfile hitProfile;

    public void OnHit(float strength)
    {
        // Play(profile, scale): scale clamps to >= 0 and stacks with profile.intensity.
        cameraShake.Play(hitProfile, strength);
    }
}
```

Call `Stop()` to cancel early and return the camera to its rest pose. The driver
samples in `LateUpdate` so it runs after gameplay camera movement.

## Controls

The library itself needs no input. The optional demo driver in
`Assets/CameraShake/Presets/ShakePresetDemo.cs` binds keys `1`-`3` to the
built-in presets (LightHit, HeavyImpact, Recoil) and `0` to stop, for quick feel
checks in Play mode.

## Build steps

1. Open the containing project in Unity 2021.3 LTS or newer.
2. Copy `Assets/CameraShake/` into the project.
3. Press Play in a scene with a `CameraShake` component, or build through
   **File > Build Settings** as usual for your target platform.

## Screenshots

![Camera shake demo](docs/screenshots/demo.gif)

*GIF placeholder: LightHit, HeavyImpact, and Recoil presets side by side.*

## Layout

```
Assets/CameraShake/Runtime/
  ShakeCurve.cs      Serializable curve: envelope, frequency, translation, rotation
  ShakeProfile.cs    ScriptableObject stacking curves with a global intensity
  CameraShake.cs     Additive MonoBehaviour driver (Play/Stop, LateUpdate sampling)
Assets/CameraShake/Presets/
  ShakePresets.cs    Runtime factory for starter profiles
  ShakePresetDemo.cs Keyboard demo driver (1-3 play, 0 stop)
```

## Notes and limitations

- `CameraShake` captures the local rest pose in `Awake` and restores it when a
  shake finishes; pose changes made by other scripts mid-shake are overwritten
  (tracked in the issue tracker).
- One profile plays at a time; calling `Play` again replaces the active shake.

## License

MIT (c) 2026 Freya Holm. See [LICENSE](LICENSE).
