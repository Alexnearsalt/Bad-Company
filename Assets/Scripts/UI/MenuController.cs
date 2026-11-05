using System;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] private UIManager UiManager;
    //[SerializeField] private GameObject settings;
    [SerializeField] private SwitchPanel panel;
    private bool IsOpenMenuUI;
    
    private void OnEnable()
    {
        if (UiManager != null) UiManager.OpenMenuUI += OnOpenMenu;
    }

    private void OnDisable()
    {
        if (UiManager != null) UiManager.OpenMenuUI -= OnOpenMenu;
    }

    private void OpenMenu()
    {
        panel.OpenSettingsMenu();
    }

    private void CloseMenu()
    {
       panel.CloseMenu();
    }

    private void SwichSneses()
    {
        
    }

    private void OnOpenMenu(bool value)
    {
        if (!value) return; 

        IsOpenMenuUI = !IsOpenMenuUI; 
        if (IsOpenMenuUI)
            OpenMenu();
        else
            CloseMenu();
    }
}