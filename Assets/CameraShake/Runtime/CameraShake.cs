using UnityEngine;

namespace CameraShake
{
    /// <summary>
    /// Additive camera shake driver. Attach to a camera or camera pivot, assign a
    /// default profile, and call <see cref="Play"/> to start a shake.
    /// </summary>
    [DisallowMultipleComponent]
    public class CameraShake : MonoBehaviour
    {
        [Tooltip("Profile used by PlayDefault when no explicit profile is passed.")]
        [SerializeField] ShakeProfile defaultProfile;

        [Tooltip("Scales playback speed; 1 plays at authored speed.")]
        [Min(0f)] [SerializeField] float playbackSpeed = 1f;

        Transform cachedTransform;
        Vector3 restLocalPosition;
        Quaternion restLocalRotation;
        ShakeProfile activeProfile;
        float age;
        float amplitudeScale = 1f;

        public bool IsPlaying => activeProfile != null;

        public ShakeProfile ActiveProfile => activeProfile;

        void Awake()
        {
            EnsureCached();
        }

        /// <summary>Start (or replace) a shake using an explicit profile.</summary>
        public void Play(ShakeProfile profile, float scale = 1f)
        {
            if (profile == null)
                return;

            EnsureCached();
            activeProfile = profile;
            amplitudeScale = Mathf.Max(0f, scale);
            age = 0f;
        }

        /// <summary>Start a shake using the profile assigned in the inspector.</summary>
        public void PlayDefault(float scale = 1f) => Play(defaultProfile, scale);

        /// <summary>Stop immediately and optionally snap back to the rest pose.</summary>
        public void Stop(bool resetToRest = true)
        {
            activeProfile = null;
            if (resetToRest && cachedTransform != null)
                ApplyRest();
        }

        void LateUpdate()
        {
            if (activeProfile == null || cachedTransform == null)
                return;

            age += Time.deltaTime * Mathf.Max(0f, playbackSpeed);
            if (age >= activeProfile.Duration)
            {
                activeProfile = null;
                ApplyRest();
                return;
            }

            Vector3 translation = activeProfile.EvaluateTranslation(age) * amplitudeScale;
            Vector3 rotation = activeProfile.EvaluateRotation(age) * amplitudeScale;

            cachedTransform.localPosition = restLocalPosition + translation;
            cachedTransform.localRotation = restLocalRotation * Quaternion.Euler(rotation);
        }

        void EnsureCached()
        {
            if (cachedTransform != null)
                return;

            cachedTransform = transform;
            restLocalPosition = cachedTransform.localPosition;
            restLocalRotation = cachedTransform.localRotation;
        }

        void ApplyRest()
        {
            cachedTransform.localPosition = restLocalPosition;
            cachedTransform.localRotation = restLocalRotation;
        }
    }
}
