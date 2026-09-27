using FishNet.Object;
using UnityEngine;

public class ItemExit : NetworkBehaviour
{
    [SerializeField] private QuotaManager quotaManager;

    public void AcceptItem(ItemData itemData)
    {
        quotaManager.AddItem(itemData);
    }
}
