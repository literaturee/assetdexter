using UnityEngine;

/// <summary>
/// Demonstração interativa mínima para o projeto Youpou Unity.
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
        GUILayout.Label("Projeto simples em Unity e C#.");

        if (GUILayout.Button($"Cliques: {_clicks}", GUILayout.Height(44f)))
        {
            _clicks++;
        }

        GUILayout.EndArea();
    }
}
