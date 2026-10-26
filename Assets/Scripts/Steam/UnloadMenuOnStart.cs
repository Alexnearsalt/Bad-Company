using UnityEngine;
using UnityEngine.SceneManagement;

public class UnloadMenuOnStart : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "ConnectionSceneSteam";

    private void Start()
    {
        var menu = SceneManager.GetSceneByName(menuSceneName);
        if (menu.isLoaded)
            SceneManager.UnloadSceneAsync(menu);
    }
}