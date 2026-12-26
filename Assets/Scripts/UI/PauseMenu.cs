using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public sealed class PauseMenu : MonoBehaviour
{
    private const int AudioSection = 1;

    [SerializeField] private SwitchPanel panel;
    [SerializeField] private SwitchPanel sections;
    [SerializeField] private Cursor cursor;
    [SerializeField] private GameObject leaveMatchButton;
    [Inject] private NetworkSession session;
    [Inject] private WindowNavigation<WindowType> navigation;

    private CharacterController controls;
    public bool IsOpen => panel.IsOpen;

    private void Awake() => controls = new CharacterController();

    private void OnEnable()
    {
        navigation.WindowChanged += Display;
        controls.UI.OpenMenu.performed += OnEscape;
        controls.UI.Enable();
        SceneManager.sceneLoaded += OnSceneLoaded;
        session.Ended += OnSessionEnded;
    }

    private void OnDisable()
    {
        navigation.WindowChanged -= Display;
        controls.UI.OpenMenu.performed -= OnEscape;
        controls.UI.Disable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        session.Ended -= OnSessionEnded;
    }

    private void OnDestroy() => controls?.Dispose();

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (session.InGame)
            navigation.Reset(WindowType.Gameplay);
    }

    private void OnSessionEnded() => navigation.Reset(WindowType.MainMenu);

    private void Display(WindowType window)
    {
        if (window == WindowType.Settings)
        {
            leaveMatchButton.SetActive(session.InGame);
            sections.OpenPanel(AudioSection);
            panel.OpenPanel(0);
        }
        else
        {
            panel.HideAll();
        }

        if (window == WindowType.Gameplay)
            cursor.HideCursor();
        else
            cursor.ShowCursor();
    }

    public void Back()
    {
        if (navigation.CanGoBack)
            navigation.Back();
    }

    public void LeaveMatch()
    {
        if (session.InGame)
            session.Leave();
    }

    private void OnEscape(InputAction.CallbackContext context)
    {
        if (navigation.CanGoBack)
            navigation.Back();
        else if (session.InGame)
            navigation.Open(WindowType.Gameplay, WindowType.Settings);
    }
}
