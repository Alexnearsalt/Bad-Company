using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;

public class QuotaDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    private readonly SyncVar<string> text = new();
    private string pending;

    private void Awake() => text.OnChange += OnTextChanged;

    public override void OnStartServer()
    {
        if (pending != null)
            text.Value = pending;
    }

    public override void OnStartClient() => textField.SetText(text.Value);

    public void DisplayText(List<ItemData> itemList)
    {
        var text = "";
        foreach (var item in itemList)
            text += $"{item.itemLocName.GetLocalizedString()} \n";
        if (IsServerInitialized)
            this.text.Value = text;
        else
            pending = text;
    }

    private void OnTextChanged(string previous, string next, bool asServer) => textField.SetText(next);
}