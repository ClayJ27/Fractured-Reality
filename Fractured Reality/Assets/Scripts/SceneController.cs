using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    [SerializeField] private string load_game = "ClayTestScene";
    [SerializeField] private string title_screen = "TitleScreen";
    [SerializeField] private string credits_screen = "CreditsScreen";
    [SerializeField] private string settings_screen = "SettingsScreen";

    public void StartGame()
    {
        SceneManager.LoadScene(load_game);
    }


    public void TitleScreen()
    {
        SceneManager.LoadScene(title_screen);
    }


    public void CreditsScreen()
    {
        SceneManager.LoadScene(credits_screen);
    }


    public void SettingsScreen()
    {
        SceneManager.LoadScene(settings_screen);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}