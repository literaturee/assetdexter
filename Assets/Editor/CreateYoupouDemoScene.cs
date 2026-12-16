using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Cria a cena demo para que o projeto abra sem arquivos de cena serializados à mão.
/// </summary>
public static class CreateYoupouDemoScene
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string ScenePath = ScenesFolder + "/YoupouDemo.unity";

    [MenuItem("Tools/Youpou/Create Demo Scene")]
    public static void CreateScene()
    {
        if (!AssetDatabase.IsValidFolder(ScenesFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera demoCamera = cameraObject.GetComponent<Camera>();
        demoCamera.orthographic = true;
        demoCamera.orthographicSize = 5f;
        demoCamera.clearFlags = CameraClearFlags.SolidColor;
        demoCamera.backgroundColor = new Color(0.12f, 0.14f, 0.18f, 1f);

        GameObject demoObject = new GameObject("Youpou Demo");
        demoObject.AddComponent<YoupouDemo>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Youpou Unity",
            "Cena criada em Assets/Scenes/YoupouDemo.unity. Pressione Play para testar.",
            "OK");
    }
}
