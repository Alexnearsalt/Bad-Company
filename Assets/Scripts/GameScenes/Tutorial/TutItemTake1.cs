using System.Linq;
using FishNet.Object;
using UnityEngine;

public class TutItemTake1 : NetworkBehaviour, IAcceptable
{
    [SerializeField] private TPManager _tpManager;
    private ItemData[] _items;
    public bool CanAccept(ItemInfo item) => true;
    
    public void AcceptItem(ItemInfo info)
    {
        if (info.Info.itemID == "steel")
            _tpManager.EnablePlatform(1);
    }
}
