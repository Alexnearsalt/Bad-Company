using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Steamworks;
using System.Linq;
using JetBrains.Annotations;
using Steamworks.Data;
using TMPro;
using UnityEngine.UI;
using Image = Steamworks.Data.Image;

public class SteamworksMenu : MonoBehaviour
{
    [SerializeField] private PanelPlayer PanelPlayer;
    [SerializeField] private TMP_Dropdown dropPanel;
    private Dictionary<SteamId, string> playersFriendsList = new Dictionary<SteamId, string>();
    private List<TMP_Dropdown.OptionData>  options = new List<TMP_Dropdown.OptionData>();
    private Image? avatar;


    public void AddingToFriendsList(Lobby lobby)
    {
        if (dropPanel == null) return;
        dropPanel.ClearOptions(); 
        foreach (var friend in lobby.Members)
        {
            playersFriendsList.Add(friend.Id, friend.Name);
            options = AddDropPanelSteamNickMame();
            dropPanel.AddOptions(options);
            Debug.Log($"playersFriendsList: {playersFriendsList}");
        }
    }

    private List<TMP_Dropdown.OptionData> AddDropPanelSteamNickMame()
    {
        return playersFriendsList.Select(kvp => new TMP_Dropdown.OptionData(kvp.Value)).ToList();
    }

    public void ExaminationAddedNicks()
    {
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
        string[] nicknames = new string[]
        {
            "ShadowHunter", "DarkWolf", "NeonBlade", "CyberFox", "GhostRider",
            "IronFist", "StormBreaker", "NightOwl", "PhantomX", "VenomStrike",
            "FrostByte", "ThunderCat", "SilentEcho", "CrimsonMoon", "ZeroCool",
            "RavenClaw", "BlazeRunner", "ToxicWave", "LunarKnight", "VortexKing"
        };

        foreach (string nick in nicknames)
        {
            options.Add(new TMP_Dropdown.OptionData(nick));
            dropPanel.AddOptions(options);
        }
    }

    /*
    private async void SteamGetAvatar(SteamId steamId)
    {
        avatar = await SteamFriends.GetLargeAvatarAsync(steamId);
    }

    private IEnumerator FetchAvatar(SteamId steamId)
    {
        var avatarInt = SteamFriends.GetLargeAvatarAsync(steamId);
        yield return null;
    }
    */
}