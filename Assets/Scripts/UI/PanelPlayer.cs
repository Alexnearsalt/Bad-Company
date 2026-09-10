using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PanelPlayer : MonoBehaviour
{
    [SerializeField] private TMP_Text PlayerNameSteam;
    [SerializeField] private Button ButtonReadiness;
    [SerializeField] private Image PlayerAvatarSteam;
    private ColorBlock ButtonColors;

    public TMP_Text Text { get; set; }
    public Button ButtonReadines { get; set; }


    public void ChangePlayerName(string playerName)
    {
        PlayerNameSteam.text = playerName;
    }

    public void ChangeButtonReadiness()
    {
        ButtonColors = ButtonReadiness.colors;
        ButtonColors.normalColor = Color.green;
        ButtonReadiness.colors = ButtonColors;
    }

    public void ChangeButtonNotReadiness()
    {
        ButtonColors = ButtonReadiness.colors;
        ButtonColors.normalColor = Color.red;
        ButtonReadiness.colors = ButtonColors;
    }

    public void ChangePlayerAvatar(Image  playerAvatar)
    {
        PlayerAvatarSteam =  playerAvatar;
    }
}