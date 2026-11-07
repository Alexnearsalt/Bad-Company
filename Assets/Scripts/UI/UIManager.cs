//using System;
//using Unity.VectorGraphics;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using Scene = UnityEngine.SceneManagement.Scene;

//public class UIManager : MonoBehaviour
//{
//    [SerializeField] private LobbyActions lobbyActions;
//    [SerializeField] private SwitchPanel SwitchPanel;
//    private CharacterController _controller;
//    private GameInput _gameInput;
//    public event Action<bool> OpenMenuUI;
//    private bool IsSwichScene;

//    private void OnEnable()
//    {
//        lobbyActions.SwitchScenes += SwitchScene;
//        lobbyActions.SceneLoaded += Sceneload;
//    }


//    private void OnDisable()
//    {
//        lobbyActions.SwitchScenes -= SwitchScene;
//        lobbyActions.SceneLoaded -= Sceneload;
//    }

//    private void Sceneload(bool obj)
//    {
//        if (obj) SwitchPanel.CloseMenu();
//    }

//    private void SwitchScene(bool value)
//    {
//        IsSwichScene = value;
//        // Debug.Log($"SwitchScene : {IsSwichScene}");
//        _controller = new CharacterController();
//        _controller.Enable();
//        Initialize(_controller);
//    }

//    private void Initialize(CharacterController controller)
//    {
//        _gameInput = new GameInput(controller);
//        _gameInput.OpenMenuUi += OnOpenMenu;
//        controller.Enable();
//    }

//    private void OnDestroy()
//    {
//        if (_gameInput != null)
//            _gameInput.OpenMenuUi -= OnOpenMenu;

//        _controller?.Disable();
//        _controller?.Dispose();
//    }

//    private void OnOpenMenu(bool value)
//    {
//        OpenMenuUI?.Invoke(value);
//    }
//}