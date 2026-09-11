using UnityEngine;

public class ItemExit : MonoBehaviour
{
    [SerializeField] private QuotaManager quotaManager;

    public void AcceptItem(ItemData itemData)
    {
        quotaManager.AddItem(itemData);
    }
}
