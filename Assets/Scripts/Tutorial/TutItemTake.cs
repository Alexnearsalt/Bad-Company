using FishNet.Object;
using UnityEngine;

public class TutItemTake : NetworkBehaviour, IAcceptable
{
    [SerializeField] private TPManager _tpManager;
    public bool CanAccept(ItemInfo item) => true;
    
    public void AcceptItem(ItemInfo info)
    {
        if (info.Info.itemID == "steel")
            _tpManager.EnablePlatform(1);
    }
}
