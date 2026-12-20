using UnityEngine;

public class MenuManager : MonoBehaviour
{
    private bool gameStarted;
    public LoadingScreen loadingScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameStarted = false;

        loadingScreen.FadeOut();
    }

   
    public void StartGame()
    {
        if (!gameStarted)
        {
            gameStarted = true;
            loadingScreen.FadeIn();
        }
    }
}
