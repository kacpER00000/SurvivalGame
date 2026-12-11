using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void QuitButton() => Quit();

    public static void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
