using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Astral
{
    public static class ObservatoryBuilder
    {
        const string Path = "Assets/Final/AstralObservatory.unity";

        [MenuItem("Tools/Astral/Build Phase 1")]
        public static void Build()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != Path || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("Open "+Path+" in Edit Mode first.");
                return;
            }
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var surface in root.GetComponentsInChildren<ObservatorySurface>())
                    surface.Rebuild();
                foreach (var mount in root.GetComponentsInChildren<TelescopeMount>())
                    mount.EnsureBody();
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (EditorSceneManager.SaveScene(scene)) Debug.Log("Saved Astral Observatory Phase 1");
        }
    }
}
