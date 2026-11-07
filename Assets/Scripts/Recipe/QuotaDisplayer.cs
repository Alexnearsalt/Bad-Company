using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;

public class QuotaDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    private readonly SyncVar<string> text = new();

    private void Awake() => text.OnChange += OnTextChanged;

    public void DisplayText(List<ItemData> itemList)
    {
        if (!IsServerStarted)
            return;
        var text = "";
        foreach (var item in itemList)
            text += $"{item.itemLocName.GetLocalizedString()} \n";
        this.text.Value = text;
    }

    private void OnTextChanged(string previous, string next, bool asServer) => textField.SetText(next);
}