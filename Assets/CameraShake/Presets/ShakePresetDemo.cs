using UnityEngine;

namespace CameraShake
{
    /// <summary>
    /// Keyboard demo driver: keys 1-3 play the built-in presets and 0 stops the
    /// shake. Attach next to a CameraShake component for quick feel checks.
    /// </summary>
    [RequireComponent(typeof(CameraShake))]
    public class ShakePresetDemo : MonoBehaviour
    {
        CameraShake shake;
        ShakeProfile[] presets;

        void Awake()
        {
            shake = GetComponent<CameraShake>();
            presets = ShakePresets.All();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                shake.Play(presets[0]);
            else if (Input.GetKeyDown(KeyCode.Alpha2))
                shake.Play(presets[1]);
            else if (Input.GetKeyDown(KeyCode.Alpha3))
                shake.Play(presets[2]);
            else if (Input.GetKeyDown(KeyCode.Alpha0))
                shake.Stop();
        }

        void OnDestroy()
        {
            if (presets == null)
                return;

            for (int i = 0; i < presets.Length; i++)
            {
                if (presets[i] != null)
                    Destroy(presets[i]);
            }
        }
    }
}
