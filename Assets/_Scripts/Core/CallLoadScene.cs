using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            SceneManager.instance.CallSceneLoad(loadParameters[i].sceneName, loadParameters[i].loadMode);
        }
    }

    public void OnUnloadCall()
    {
        for (int i = 0; i < unloadParameters.Length; i++)
        {
            SceneManager.instance.CallSceneUnload(unloadParameters[i]);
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
            SceneManager.instance.CallSceneToggle(loadParameters[i].sceneName, loadParameters[i].loadMode);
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
        SceneManager.instance.CallSceneLoad("MainMenu", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }
}