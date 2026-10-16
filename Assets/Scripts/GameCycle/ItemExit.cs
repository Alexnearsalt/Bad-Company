using FishNet.Object;
using UnityEngine;

public class ItemExit : NetworkBehaviour, IAcceptable
{
    [SerializeField] private QuotaManager quotaManager;

    public bool CanAccept(ItemInfo item) => true;

    public void AcceptItem(ItemInfo info)
    {
        quotaManager.AddItem(info.Info);
    }
}
