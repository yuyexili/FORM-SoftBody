using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Also callable from Unity -batchmode -nographics -executeMethod FormChecks.Run
public static class FormChecks
{
    [MenuItem("Tools/FORM/Run regression checks")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Stop Play mode before starting checks.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        if (Application.isBatchMode)
        {
            PressureStudio.RunHeadless();
            return;
        }
        Directory.CreateDirectory("Tools");
        File.WriteAllText("Tools/inspect.once", string.Empty);
        EditorApplication.EnterPlaymode();
    }
}
