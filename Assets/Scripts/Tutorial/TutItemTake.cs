using System.Linq;
using FishNet.Object;
using UnityEngine;

public class TutItemTake : NetworkBehaviour, IAcceptable
{
    [SerializeField] private TPManager _tpManager;
    [SerializeField] private int stage;
    [SerializeField] private bool flagCog;
    [SerializeField] private bool flagTele;
    public bool CanAccept(ItemInfo item) => true;
    
    public void AcceptItem(ItemInfo info)
    {
        switch (stage)
        {
            case 1:
                if (info.Info.itemID == "steel")
                    _tpManager.EnablePlatform(1);
                break;
            case 2:
                switch (info.Info.itemID)
                {
                    case "cog":
                        if (flagTele == true)
                        {
                            _tpManager.EnablePlatform(2);
                            break;
                        }
                        flagCog = true;
                        break;
                    case "telescope":
                        if (flagCog == true)
                        {
                            _tpManager.EnablePlatform(2);
                            break;
                        }
                        flagTele = true;
                        break;
                }
                break;
        }
        
    }
}
