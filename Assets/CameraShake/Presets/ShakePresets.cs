using UnityEngine;

namespace CameraShake
{
    /// <summary>
    /// Factory helpers for runtime-created starter profiles. Each profile is a
    /// transient ScriptableObject instance; cache it if you need to reuse it.
    /// </summary>
    public static class ShakePresets
    {
        public static ShakeProfile LightHit() => Build(
            "LightHit",
            intensity: 1f,
            Decay(amplitude: 1f, duration: 0.18f, frequency: 18f,
                translation: new Vector3(0.04f, 0.05f, 0f),
                rotation: new Vector3(0f, 0f, 1.2f)));

        public static ShakeProfile HeavyImpact() => Build(
            "HeavyImpact",
            intensity: 1.25f,
            Decay(amplitude: 1.6f, duration: 0.45f, frequency: 11f,
                translation: new Vector3(0.22f, 0.28f, 0.05f),
                rotation: new Vector3(1.5f, 2f, 3.5f)),
            Decay(amplitude: 0.5f, duration: 0.6f, frequency: 5f,
                translation: new Vector3(0.08f, 0.1f, 0f),
                rotation: new Vector3(0f, 0f, 1f),
                phase: 0.35f));

        public static ShakeProfile Recoil() => Build(
            "Recoil",
            intensity: 1f,
            Decay(amplitude: 1f, duration: 0.16f, frequency: 22f,
                translation: new Vector3(0f, 0.06f, 0.04f),
                rotation: new Vector3(-2.5f, 0f, 0f)));

        public static ShakeProfile[] All() => new[]
        {
            LightHit(),
            HeavyImpact(),
            Recoil(),
        };

        static ShakeProfile Build(string profileName, float intensity, params ShakeCurve[] curves)
        {
            ShakeProfile profile = ScriptableObject.CreateInstance<ShakeProfile>();
            profile.name = profileName;
            profile.intensity = intensity;
            profile.curves = curves;
            return profile;
        }

        static ShakeCurve Decay(
            float amplitude,
            float duration,
            float frequency,
            Vector3 translation,
            Vector3 rotation,
            float phase = 0f)
        {
            return new ShakeCurve
            {
                amplitude = new AnimationCurve(
                    new Keyframe(0f, amplitude, 0f, -amplitude * 2f),
                    new Keyframe(1f, 0f, 0f, 0f)),
                duration = duration,
                frequency = frequency,
                translation = translation,
                rotation = rotation,
                phase = phase,
            };
        }
    }
}
