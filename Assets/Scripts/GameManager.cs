using UnityEngine;

public class GameManager : MonoBehaviour
{
    public LoadingScreen loadingScreen;
    private bool sceneLoading;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneLoading = false;
        loadingScreen.FadeOut();
    }

    public void RestartGame()
    {
        if (!sceneLoading)
        {
            sceneLoading = true;
            loadingScreen.sceneName = "Game";
            loadingScreen.FadeIn();
        }
    }

    public void GoToMenu()
    {
        if (!sceneLoading)
        {
            sceneLoading = true;
            loadingScreen.sceneName = "Menu";
            loadingScreen.FadeIn();
        }
    }
}
