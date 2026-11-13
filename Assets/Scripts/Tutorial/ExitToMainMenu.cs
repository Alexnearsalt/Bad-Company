using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExitToMainMenu : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Exit);
    }
    private void Exit()
    {
        SceneManager.sceneLoaded += OnLoaded;
        SceneLoader.Instance.GoToMenu();
    }

    private static void OnLoaded(Scene s, LoadSceneMode m)
    {
        SceneManager.sceneLoaded -= OnLoaded;
        foreach (var p in FindObjectsByType<SwitchPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            p.OpenMainMenu();
    }
}