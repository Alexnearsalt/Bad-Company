using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


//Дрисня, но работает. Данную задачу в будущем можно будет решить парой строк с zenject'ом, после КТ можем обсудить
public class SettingsToggle : MonoBehaviour
{
    private const string GameSceneName = "NewWorkScene";
    private static SettingsToggle instance;
    [SerializeField] private GameObject window;
    private InputAction tab;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        window.SetActive(false);
        tab = new InputAction("Tab", InputActionType.Button, "<Keyboard>/tab");
        tab.performed += OnTabPressed;
        tab.canceled += OnTabReleased;
        tab.Enable();
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static bool InGameScene()
    {
        var scene = SceneManager.GetSceneByName(GameSceneName);
        return scene.IsValid() && scene.isLoaded;
    }

    private void OnTabPressed(InputAction.CallbackContext _)
    {
        if (!InGameScene()) 
            return;
        window.SetActive(true);
    }

    private void OnTabReleased(InputAction.CallbackContext _)
    {
        window.SetActive(false);
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == GameSceneName) 
            window.SetActive(false);
    }

    private void OnDestroy()
    {
        if (instance != this) return;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        tab.performed -= OnTabPressed;
        tab.canceled -= OnTabReleased;
        tab.Disable();
        tab.Dispose();
        instance = null;
    }
}