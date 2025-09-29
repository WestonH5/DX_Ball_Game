using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField]
    private string levelToLoadOnStart = "Level1";

    public void StartGame()
    {
        if (!string.IsNullOrEmpty(levelToLoadOnStart))
        {
            SceneManager.LoadScene(levelToLoadOnStart);
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}


