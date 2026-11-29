using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CourtCapture
{
    static RecorderController controller;

    [MenuItem("S25/Record 30 seconds (during Play)")]
    static void Record()
    {
        if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "S25_Abs")
        {
            EditorUtility.DisplayDialog("S25", "Open S25_Abs and enter Play mode first.", "OK");
            return;
        }
        if (controller != null && controller.IsRecording()) return;
        string folder = Path.GetFullPath("Recordings/S25_Abs");
        Directory.CreateDirectory(folder);
        string take = System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.Enabled = true;
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1280, OutputHeight = 720 };
        movie.OutputFile = Path.Combine(folder, take);
        movie.AudioInputSettings.PreserveAudio = false;
        settings.AddRecorderSettings(movie);
        settings.FrameRate = 30;
        settings.SetRecordModeToFrameInterval(0, 899);
        controller = new RecorderController(settings);
        controller.PrepareRecording();
        controller.StartRecording();
    }

    [MenuItem("S25/Save Game screenshot (during Play)")]
    static void Screenshot()
    {
        if (!EditorApplication.isPlaying) return;
        Directory.CreateDirectory("Recordings/S25_Abs");
        ScreenCapture.CaptureScreenshot("Recordings/S25_Abs/Game-" +
            System.DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png");
    }
}
