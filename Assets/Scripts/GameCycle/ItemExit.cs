using FishNet.Object;
using UnityEngine;

public class ItemExit : NetworkBehaviour, IAcceptable
{
    [SerializeField] private QuotaManager quotaManager;
    [SerializeField] private ProgressManager progressManager;

    public bool CanAccept(ItemInfo item) => true;
    
    // [ServerRpc(RequireOwnership = false)]
    public void AcceptItem(ItemInfo info)
    {
        if (info == null || info.Info == null) 
        {
            Debug.LogWarning("ItemExit: Received null ItemInfo or Info!");
            return;
        }

        quotaManager.AddItem(info.Info);
        progressManager.AddMoney(info.Info.price);
    }
}
