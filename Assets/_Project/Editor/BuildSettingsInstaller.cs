#if UNITY_EDITOR
using UnityEditor;

namespace NeonBreach.Editor
{
    [InitializeOnLoad]
    internal static class BuildSettingsInstaller
    {
        static BuildSettingsInstaller()
        {
            const string scenePath = "Assets/Scenes/Main.unity";
            if (EditorBuildSettings.scenes.Length == 1 && EditorBuildSettings.scenes[0].path == scenePath) return;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        }
    }
}
#endif
