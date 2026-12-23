using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on the "Main Menu" object in the Main Menu scene. The buttons call these.
public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1; // in case we came here from the pause menu
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void Quit()
    {
        Application.Quit(); // only works in the built game
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops play mode in the editor
#endif
    }
}
