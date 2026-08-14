using FishNet.Object;
using FishNet.Utility.Performance;
using UnityEngine;

public class ObjectPoolTest : ObjectPool
{
    public override void StoreObject(NetworkObject instantiated, bool asServer)
    {
        throw new System.NotImplementedException();
    }
}
