using System;
using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;

public class ItemsDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;
    [SerializeField] private RecipeCipher _recipeCipher;
    private List<string> textList;
    private int currentIndex = 0;
    private readonly SyncVar<int> syncIndex = new SyncVar<int>(0);

    private void OnEnable()
    {
        _recipeCipher.ItemsCiphered += SetText;
        syncIndex.OnChange += DisplayText;
    }

    private void OnDisable()
    {
        _recipeCipher.ItemsCiphered -= SetText;
        syncIndex.OnChange -= DisplayText;
    }

    private void Start()
    {
        SetText(_recipeCipher.ItemsText);
        DisplayText(syncIndex.Value, syncIndex.Value, false);
    }

    private void SetText(List<string> items)
    {
        textList = items;
        if (IsServerStarted)
            syncIndex.Value = 0;
        DisplayText(syncIndex.Value, syncIndex.Value, false);
    }

    [ServerRpc(RequireOwnership = false)]
    public void NextText()
    {
        if (syncIndex.Value >= textList.Count - 1)
            syncIndex.Value = 0;
        else
            syncIndex.Value += 1;
    }
    [ServerRpc(RequireOwnership = false)]
    public void LastText()
    {
        if (syncIndex.Value <= 0)
            syncIndex.Value = textList.Count - 1;
        else
            syncIndex.Value -= 1;
    }

    private void DisplayText(int prev, int next, bool asServer)
    {
        // Debug.Log($"textField null: {textField == null}");
        // Debug.Log($"textList null: {textList == null}");

        textField.SetText(textList[next]);
    }
}