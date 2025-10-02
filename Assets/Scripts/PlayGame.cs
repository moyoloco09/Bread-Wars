using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayGame : MonoBehaviour
{
    // Play() loads the scene 1
    public void Play()
    {
        SceneManager.LoadSceneAsync("Scene 1");
    }
    public void Quit()
    {
        Application.Quit();
    }
}
