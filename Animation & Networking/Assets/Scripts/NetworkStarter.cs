using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class NetworkStarter : MonoBehaviour
{
    private bool showButtons = true;

    private void OnGUI()
    {
        if (!showButtons) return;

        float width = Screen.width * 0.2f;
        float height = Screen.height * 0.08f;

        float x = (Screen.width - width) / 2f;

        float yHost = (Screen.height / 2f) - height - 10;
        float yClient = (Screen.height / 2f) + 10;

        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.textColor = Color.black;
        style.fontSize = Mathf.RoundToInt(height * 0.35f);

        Texture2D whiteTex = Texture2D.whiteTexture;
        style.normal.background = whiteTex;

        if (GUI.Button(new Rect(x, yHost, width, height), "Host", style))
        {
            showButtons = false;
            NetworkManager.Singleton.StartHost();
        }

        if (GUI.Button(new Rect(x, yClient, width, height), "Client", style))
        {
            showButtons = false;
            NetworkManager.Singleton.StartClient();
        }
    }
}
