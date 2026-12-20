using System;
using UnityEngine;

namespace CameraShake
{
    /// <summary>
    /// One additive shake component: an amplitude envelope sampled over
    /// normalized lifetime, with a frequency and translation/rotation amplitudes.
    /// </summary>
    [Serializable]
    public class ShakeCurve
    {
        [Tooltip("Amplitude over normalized lifetime (time 0..1). Values are clamped to >= 0.")]
        public AnimationCurve amplitude = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        [Tooltip("Shake frequency in cycles per second.")]
        [Min(0f)] public float frequency = 12f;

        [Tooltip("Lifetime of this component in seconds.")]
        [Min(0.01f)] public float duration = 0.4f;

        [Tooltip("Translation amplitude in meters at full envelope.")]
        public Vector3 translation = new Vector3(0.08f, 0.08f, 0f);

        [Tooltip("Rotation amplitude in degrees at full envelope.")]
        public Vector3 rotation = new Vector3(0f, 0f, 1.5f);

        [Tooltip("Phase offset in cycles, used to decorrelate stacked components.")]
        public float phase;

        // Fixed per-axis offsets keep axes from oscillating in lockstep.
        static readonly Vector3 TranslationPhase = new Vector3(0f, 0.27f, 0.54f);
        static readonly Vector3 RotationPhase = new Vector3(0.11f, 0.38f, 0.63f);

        /// <summary>Normalized envelope at <paramref name="age"/> seconds; 0 outside the lifetime.</summary>
        public float Envelope(float age)
        {
            if (duration <= 0f || age < 0f || age >= duration)
                return 0f;
            return Mathf.Max(0f, amplitude.Evaluate(age / duration));
        }

        /// <summary>Local-space translation offset at <paramref name="age"/> seconds.</summary>
        public Vector3 Offset(float age)
        {
            float envelope = Envelope(age);
            if (envelope <= 0f)
                return Vector3.zero;

            float cycles = age * frequency + phase;
            return new Vector3(
                translation.x * Oscillate(cycles + TranslationPhase.x),
                translation.y * Oscillate(cycles + TranslationPhase.y),
                translation.z * Oscillate(cycles + TranslationPhase.z)) * envelope;
        }

        /// <summary>Euler rotation offset at <paramref name="age"/> seconds.</summary>
        public Vector3 RotationOffset(float age)
        {
            float envelope = Envelope(age);
            if (envelope <= 0f)
                return Vector3.zero;

            float cycles = age * frequency + phase;
            return new Vector3(
                rotation.x * Oscillate(cycles + RotationPhase.x),
                rotation.y * Oscillate(cycles + RotationPhase.y),
                rotation.z * Oscillate(cycles + RotationPhase.z)) * envelope;
        }

        static float Oscillate(float cycles) => Mathf.Sin(cycles * Mathf.PI * 2f);
    }
}
