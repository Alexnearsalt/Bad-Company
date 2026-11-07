using FishNet.Object;
using FishNet.Object.Synchronizing;
using TMPro;
using UnityEngine;

public class MoneyDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;

    private readonly SyncVar<int> amount = new();

    private void Awake() => amount.OnChange += OnAmountChanged;

    public override void OnStartClient() => textField.SetText(amount.Value.ToString());

    public void DisplayText(int amount)
    {
        if (!IsServerStarted)
            return;
        this.amount.Value = amount;
    }

    private void OnAmountChanged(int previous, int next, bool asServer) => textField.SetText(next.ToString());
}