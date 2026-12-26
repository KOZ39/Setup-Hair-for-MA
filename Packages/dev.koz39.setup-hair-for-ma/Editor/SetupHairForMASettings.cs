using UnityEditor;
using UnityEditor.Compilation;

namespace KOZ39.SetupHairForMA
{
    internal static class SetupHairForMASettings
    {
        private const string AutoAddCollidersMenuPath =
            "Tools/"
            + SetupHairForMAPackageInfo.DisplayName
            + "/Auto-Add PhysBone Colliders (Experimental)";

        private const string AutoAddCollidersKey =
            SetupHairForMAPackageInfo.PreferencesPrefix + "AutoAddColliders";

        internal static bool AutoAddColliders
        {
            get => !HasColliderFitter && EditorPrefs.GetBool(AutoAddCollidersKey, true);
            private set => EditorPrefs.SetBool(AutoAddCollidersKey, value);
        }

        // Collider Fitter leaves colliders that are already on the hair as they are.
        internal static bool HasColliderFitter =>
            CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(
                "dev.koz39.collider-fitter"
            ) != null;

        [MenuItem(AutoAddCollidersMenuPath, true)]
        private static bool ValidateToggleAutoAddColliders()
        {
            Menu.SetChecked(AutoAddCollidersMenuPath, AutoAddColliders);

            return !HasColliderFitter;
        }

        [MenuItem(AutoAddCollidersMenuPath)]
        private static void ToggleAutoAddColliders() => AutoAddColliders = !AutoAddColliders;
    }
}
