using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PanelPlayer : MonoBehaviour
{
    [SerializeField] private TMP_Text TmpText;
    [SerializeField] private Button ButtonReadiness;

    public TMP_Text Text { get; set; }
    public Button ButtonReadines { get; set; }

    public void ChangePlayerName(string playerName)
    {
        TmpText.text = playerName;
    }

    private void ChangeButtonReadiness()
    {
        
    }
}