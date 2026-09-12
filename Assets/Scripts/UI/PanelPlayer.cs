using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Steamworks;
using Steamworks.Data;
using Color = UnityEngine.Color;

public class PanelPlayer : MonoBehaviour
{
    [SerializeField] private TMP_Text PlayerNameSteam;
    [SerializeField] private Button ButtonReadiness;
    // [SerializeField] private RawImage PlayerAvatarSteam;
    private ColorBlock ButtonColors;
    private CallbackType lobbyChatUpdateCallback;
    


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

    public void ChangePlayerAvatar(RawImage playerAvatar)
    {
        //PlayerAvatarSteam = playerAvatar;
    }
    
}