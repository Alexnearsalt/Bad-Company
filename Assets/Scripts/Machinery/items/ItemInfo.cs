using UnityEngine;

public class ItemInfo : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    public ItemData Info => _itemData;
}
