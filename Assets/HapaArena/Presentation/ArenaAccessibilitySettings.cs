using System;
using System.IO;
using UnityEngine;

namespace Hapa.Arena.Presentation
{
    [Serializable]
    public sealed class ArenaAccessibilityProfile
    {
        public int schemaVersion = 1;
        public bool subtitles = true;
        public bool meaningfulAudioCaptions = true;
        public bool reducedMotion;
        public bool noFlash;
        public bool highContrast;
        public bool grayscaleSafe = true;
        public bool cognitiveLoadMode;
        public bool holdToToggle;
        public bool reducedEffects;
        public bool focusEnhancement = true;
        public bool photosensitivitySafe;
        public float textScale = 1.25f;
        public float hudScale = 1.15f;
        public float animationSpeed = 1f;
        public float cameraMotion = 1f;
        public float masterVolume = 1f;
        public string inputPreset = "keyboard-controller-remappable";

        public static ArenaAccessibilityProfile SafeDefault() => new()
        {
            subtitles = true, meaningfulAudioCaptions = true, reducedMotion = true,
            noFlash = true, reducedEffects = true, focusEnhancement = true, photosensitivitySafe = true, grayscaleSafe = true, textScale = 1.5f, hudScale = 1.25f,
            cameraMotion = 0f, masterVolume = .8f
        };

        public void Normalize()
        {
            schemaVersion = 1;
            textScale = Mathf.Clamp(textScale, 1f, 2f);
            hudScale = Mathf.Clamp(hudScale, 1f, 2f);
            cameraMotion = Mathf.Clamp01(cameraMotion);
            animationSpeed = Mathf.Clamp(animationSpeed,.25f,2f);
            masterVolume = Mathf.Clamp01(masterVolume);
            if (string.IsNullOrWhiteSpace(inputPreset)) inputPreset = "keyboard-controller-remappable";
            if (reducedMotion) cameraMotion = 0f;
            if (noFlash) reducedMotion = true;
            if (photosensitivitySafe) { noFlash = true; reducedEffects = true; }
        }
    }

    /// <summary>Presentation-only, available from first launch; never changes authoritative simulation.</summary>
    public sealed class ArenaAccessibilitySettings : MonoBehaviour
    {
        [SerializeField] private ArenaAccessibilityProfile current = ArenaAccessibilityProfile.SafeDefault();
        public ArenaAccessibilityProfile Current => current;
        public event Action<ArenaAccessibilityProfile> Changed;
        public string StoragePath => Path.Combine(Application.persistentDataPath, "hapa-arena-accessibility.v1.json");

        public void LoadBeforeFirstPlay()
        {
            try
            {
                current = File.Exists(StoragePath) ? JsonUtility.FromJson<ArenaAccessibilityProfile>(File.ReadAllText(StoragePath)) : ArenaAccessibilityProfile.SafeDefault();
                if (current == null || current.schemaVersion != 1) current = ArenaAccessibilityProfile.SafeDefault();
            }
            catch { current = ArenaAccessibilityProfile.SafeDefault(); }
            current.Normalize(); Changed?.Invoke(current);
        }

        public void Preview(ArenaAccessibilityProfile value)
        {
            current = value ?? ArenaAccessibilityProfile.SafeDefault(); current.Normalize(); Changed?.Invoke(current);
        }

        public void Save()
        {
            current.Normalize(); Directory.CreateDirectory(Path.GetDirectoryName(StoragePath) ?? Application.persistentDataPath);
            var temporary = StoragePath + ".tmp"; File.WriteAllText(temporary, JsonUtility.ToJson(current, true));
            if (File.Exists(StoragePath)) File.Delete(StoragePath); File.Move(temporary, StoragePath); Changed?.Invoke(current);
        }

        public void ResetToSafeDefaults() { current = ArenaAccessibilityProfile.SafeDefault(); Save(); }
    }
}
