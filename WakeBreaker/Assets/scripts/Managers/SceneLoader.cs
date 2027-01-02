using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum SceneName
{
    Title,
    Lobby,
    MainGame,
}
public class SceneLoader : PersistentManagers<SceneLoader>
{
   
    
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeTime = 0.5f;

    protected override void Init()
    {
        base.Init();
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        
    }

    public void LoadScene(SceneName sceneName)
    {
        LoadScene(sceneName.ToString());
    }
    
    public void LoadScene(string sceneName)
    {
        StopAllCoroutines();
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        canvasGroup.blocksRaycasts = true;
        yield return Fade(1);
        SceneManager.LoadScene(sceneName);
        yield return Fade(0);
        canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        while (!Mathf.Approximately(canvasGroup.alpha, targetAlpha))
        {
            yield return null;
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, 
                targetAlpha, Time.deltaTime / fadeTime);
        }
    }
}
