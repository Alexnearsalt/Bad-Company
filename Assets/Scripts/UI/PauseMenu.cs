using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public sealed class PauseMenu : MonoBehaviour
{
    [SerializeField] private SwitchPanel panel;
    [SerializeField] private SwitchPanel sections;
    [SerializeField] private Cursor cursor;
    [SerializeField] private GameObject leaveMatchButton;
    [Inject] private NetworkSession session;

    private CharacterController controls;
    public bool IsOpen => panel.IsOpen;
    public event Action Closed;

    private void Awake() => controls = new CharacterController();

    private void OnEnable()
    {
        controls.UI.OpenMenu.performed += ToggleSettings;
        controls.UI.Enable();
        SceneManager.sceneLoaded += OnSceneLoaded;
        session.Ended += OnSessionEnded;
    }

    private void OnDisable()
    {
        controls.UI.OpenMenu.performed -= ToggleSettings;
        controls.UI.Disable();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        session.Ended -= OnSessionEnded;
    }

    private void OnDestroy() => controls?.Dispose();

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (session.InGame)
            Hide();
    }

    private void OnSessionEnded()
    {
        panel.HideAll();
        cursor.ShowCursor();
    }

    public void Show()
    {
        leaveMatchButton.SetActive(session.InGame);
        sections.HideAll();
        panel.OpenPanel(0);
        cursor.ShowCursor();
    }

    public void Hide()
    {
        panel.HideAll();
        if (session.InGame)
            cursor.HideCursor();
    }

    public void Back()
    {
        Hide();
        if (!session.InGame)
            Closed?.Invoke();
    }

    public void LeaveMatch()
    {
        if (session.InGame)
            session.Leave();
    }

    private void ToggleSettings(InputAction.CallbackContext context)
    {
        if (!session.InGame)
            return;

        if (IsOpen)
            Hide();
        else
            Show();
    }
}
