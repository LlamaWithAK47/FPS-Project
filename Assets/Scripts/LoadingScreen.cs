using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public Animator animator;
    public CanvasGroup canvasGroup;
    public string sceneName;
   
    public void SwitchScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void FadeIn()
    {
        animator.Play("LoadingScreen_FadeIn");
    }

    public void FadeOut()
    {
        animator.Play("LoadingScreen_FadeOut");
    }
}
