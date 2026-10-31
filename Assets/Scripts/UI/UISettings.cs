using System;
using UnityEngine;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [SerializeField] private Slider MouseSens;
    

    public void SaveSettings()
    {
        try
        {
            PlayerPrefs.SetFloat("MouseSensitivity", MouseSens.value);
            PlayerPrefs.Save(); 
            Debug.Log($"Save, MouseSensitivity: {PlayerPrefs.GetFloat("MouseSensitivity")}");
        }
        catch (Exception e)
        {
            Debug.Log(e);
            throw;
        }
    }
}