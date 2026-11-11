using UnityEngine;

public class TutItemTake : MonoBehaviour, IAcceptable
{
    [SerializeField] private TPManager _tpManager;
    public bool CanAccept(ItemInfo item) => true;
    
    public void AcceptItem(ItemInfo info)
    {
        if (info.Info.itemID == "steel")
            _tpManager.EnablePlatform(1);
    }
}
