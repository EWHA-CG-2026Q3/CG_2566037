using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CourtProbeBake
{
    const string Court = "Assets/S25/02_RainCourt.unity";
    const string Map = "Assets/S25/CourtReflection.exr";

    static CourtProbeBake()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Queue(scene);
        Queue(SceneManager.GetActiveScene());
    }

    static void Queue(Scene scene)
    {
        if (scene.path == Court)
            EditorApplication.delayCall += () => { if (!AssetDatabase.LoadAssetAtPath<Cubemap>(Map)) Bake(); };
    }

    [MenuItem("S25/Bake Rain Court Reflection")]
    static void Bake()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Court || EditorApplication.isPlayingOrWillChangePlaymode) return;
        var probe = GameObject.Find("Court Reflection").GetComponent<ReflectionProbe>();
        if (!Lightmapping.BakeReflectionProbe(probe, Map))
        {
            Debug.LogError("Court Reflection bake failed. See the Unity Console.");
            return;
        }
        AssetDatabase.ImportAsset(Map, ImportAssetOptions.ForceSynchronousImport);
        var cube = AssetDatabase.LoadAssetAtPath<Cubemap>(Map);
        if (!cube) { Debug.LogError("CourtReflection.exr did not import as a cubemap."); return; }
        probe.bakedTexture = cube;
        EditorUtility.SetDirty(probe);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
