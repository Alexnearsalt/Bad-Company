using FishNet.Object;
using UnityEngine;
using Zenject;

public class ItemExit : NetworkBehaviour, IAcceptable
{
    [SerializeField] private QuotaManager quotaManager;
    [Inject] private ProgressManager progress;
    
    public bool CanAccept(ItemInfo item)
    {
        return item != null && item.Info != null;
    }
    
    [Server]
    public void AcceptItem(ItemInfo info)
    {
        if (info == null || info.Info == null)
        {
            Debug.LogWarning("ItemExit: Received null ItemInfo or ItemData.", this);
            return;
        }

        if (quotaManager == null)
        {
            Debug.LogError("ItemExit: QuotaManager is not assigned in Inspector.", this);
            return;
        }

        var submittedItem = info.Info;
        
        quotaManager.AddItem(submittedItem);
        var completedRound = quotaManager.SubmitRecipe(submittedItem);
        if (progress != null)
            progress.AddMoney(submittedItem.price);
        else
            Debug.LogWarning("ItemExit: ProgressManager.Instance is null; money was not added.", this);

        if (completedRound)
            Debug.Log("ItemExit: Correct recipe submitted.", this);
    }
}
