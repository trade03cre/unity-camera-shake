using System;
using UnityEngine;

namespace CameraShake
{
    /// <summary>
    /// Reusable camera shake asset: a stack of additive curves with a global
    /// intensity multiplier. Duration is the longest curve lifetime.
    /// </summary>
    [CreateAssetMenu(menuName = "Camera Shake/Shake Profile", fileName = "NewShakeProfile")]
    public class ShakeProfile : ScriptableObject
    {
        [Tooltip("Global multiplier applied to every curve in this profile.")]
        [Range(0f, 4f)] public float intensity = 1f;

        [Tooltip("Additive curves; each one runs until its own duration elapses.")]
        public ShakeCurve[] curves = Array.Empty<ShakeCurve>();

        /// <summary>Total lifetime in seconds (0 when the profile has no curves).</summary>
        public float Duration
        {
            get
            {
                ShakeCurve[] list = curves;
                if (list == null)
                    return 0f;

                float longest = 0f;
                for (int i = 0; i < list.Length; i++)
                {
                    ShakeCurve curve = list[i];
                    if (curve != null && curve.duration > longest)
                        longest = curve.duration;
                }
                return longest;
            }
        }

        /// <summary>Summed translation offset at <paramref name="age"/> seconds.</summary>
        public Vector3 EvaluateTranslation(float age)
        {
            Vector3 sum = Vector3.zero;
            ShakeCurve[] list = curves;
            if (list == null)
                return sum;

            for (int i = 0; i < list.Length; i++)
            {
                ShakeCurve curve = list[i];
                if (curve != null)
                    sum += curve.Offset(age);
            }
            return sum * intensity;
        }

        /// <summary>Summed Euler rotation offset at <paramref name="age"/> seconds.</summary>
        public Vector3 EvaluateRotation(float age)
        {
            Vector3 sum = Vector3.zero;
            ShakeCurve[] list = curves;
            if (list == null)
                return sum;

            for (int i = 0; i < list.Length; i++)
            {
                ShakeCurve curve = list[i];
                if (curve != null)
                    sum += curve.RotationOffset(age);
            }
            return sum * intensity;
        }
    }
}
