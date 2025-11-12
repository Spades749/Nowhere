using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

public class CallLoadScene : MonoBehaviour
{
    [Serializable]
    public class LoadSceneParameters
    {
        public string sceneName;
        public LoadSceneMode loadMode;
    }

    public LoadSceneParameters[] loadParameters;
    public string[] unloadParameters;

    public void OnLoadCall()
    {
        for (int i = 0; i < loadParameters.Length; i++)
        {
            if (GameSceneManager.Instance != null)
            {
                if (loadParameters[i].loadMode == LoadSceneMode.Single)
                {
                    LoadSceneSingle(loadParameters[i].sceneName);
                }
                else
                {
                    LoadSceneAdditive(loadParameters[i].sceneName);
                }
            }
        }
    }

    public void OnUnloadCall()
    {
        for (int i = 0; i < unloadParameters.Length; i++)
        {
            if (GameSceneManager.Instance != null)
            {
                GameSceneManager.Instance.UnloadScene(unloadParameters[i]).Forget();
            }
        }
    }

    public void OnLoadAndUnloadCall()
    {
        OnUnloadCall();
        OnLoadCall();
    }

    public void OnToggleCall()
    {
        for (int i = 0; i < loadParameters.Length; i++)
        {
            if (GameSceneManager.Instance != null)
            {
                string sceneName = loadParameters[i].sceneName;

                if (GameSceneManager.Instance.IsSceneLoaded(sceneName))
                {
                    GameSceneManager.Instance.UnloadScene(sceneName).Forget();
                }
                else
                {
                    if (loadParameters[i].loadMode == LoadSceneMode.Single)
                    {
                        LoadSceneSingle(sceneName);
                    }
                    else
                    {
                        LoadSceneAdditive(sceneName);
                    }
                }
            }
        }
    }

    public void OnLeaveGame()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        OnUnloadCall();
        StartCoroutine(LoadMainMenuAfterUnload());
    }

    private System.Collections.IEnumerator LoadMainMenuAfterUnload()
    {
        yield return null;

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadMainMenu().Forget();
        }
    }

    private void LoadSceneSingle(string sceneName)
    {
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        if (InGameMenuManager.Instance != null)
        {
            InGameMenuManager.Instance.LoadInGameMenu();
        }
    }

    private void LoadSceneAdditive(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }
}