using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    public static SceneManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CallSceneLoad(string sceneName, LoadSceneMode loadMode)
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, loadMode);
    }

    public void CallSceneUnload(string sceneName)
    {
        print("Unload : " + sceneName);
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
    }

    public void CallSceneToggle(string sceneName, LoadSceneMode loadMode)
    {
        if (IsSceneLoaded(sceneName))
        {
            CallSceneUnload(sceneName);
        }
        else
        {
            CallSceneLoad(sceneName, loadMode);
        }
    }

    public bool IsSceneLoaded(string sceneName)
    {
        Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName);
        return scene.isLoaded;
    }
}