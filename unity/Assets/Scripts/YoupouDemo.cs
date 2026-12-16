using UnityEngine;

/// <summary>
/// Pequena demonstração de interface em Unity para o repositório Youpou.
/// </summary>
public sealed class YoupouDemo : MonoBehaviour
{
    private int _clicks;

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(24f, 24f, 440f, 220f), GUI.skin.box);
        GUILayout.Space(12f);
        GUILayout.Label("Youpou — demo Unity");
        GUILayout.Space(8f);
        GUILayout.Label("Projeto de demonstração em C#, separado do app principal em TypeScript.");

        if (GUILayout.Button($"Cliques: {_clicks}", GUILayout.Height(44f)))
        {
            _clicks++;
        }

        GUILayout.EndArea();
    }
}
