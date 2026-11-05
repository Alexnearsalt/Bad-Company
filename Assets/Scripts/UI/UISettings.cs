using System;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [SerializeField] private Slider MouseSens;
    public static float MouseSensitivity { get; private set; }

    public void SaveSettings()
    {
        try
        {
            MouseSensitivity = MouseSens.value;
            SettingManager.MouseSensitivity = MouseSens.value;
        }
        catch (Exception e)
        {
            Debug.Log(e);
            throw;
        }
    }
}