using System.Collections.Generic;
using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    [SerializeField] private List<PanelCanvas> Panels;

    public void SwitchPanels(string panelName)
    {
        foreach (var panel in Panels)
        {
            if (panel.PanelName == panelName)
            {
                panel.gameObject.SetActive(true);
            }
            else
            {
                panel.gameObject.SetActive(false);
            }
        }
    }
}