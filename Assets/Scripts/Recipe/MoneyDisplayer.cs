using FishNet.Object;
using TMPro;
using UnityEngine;

public class MoneyDisplayer : NetworkBehaviour
{
    [SerializeField] private TMP_Text textField;

    public override void OnStartServer()
    {
        base.OnStartServer();
    }
    [Client]
    public void DisplayText(int amount)
    {
        textField.text = amount.ToString();
    }
}
