using FishNet.Object;
using UnityEngine;

public class ItemExit : NetworkBehaviour, IAcceptable
{
    [Zenject.Inject] private ProgressManager progress;
    [SerializeField] private QuotaManager quotaManager;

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
        progress.AddMoney(info.Info.price);
    }
}
