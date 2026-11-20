using UnityEngine;
using FishNet.Object;

public class GravityZone : NetworkBehaviour
{
    
    [SerializeField] private  Vector3 zoneGravity;
    [SerializeField] private  GameObject defaultGravity;

    private void OnTriggerEnter(Collider obj)
    {
        if (!IsServer) return;
        Debug.Log($"Вошел: {obj.name}");
        if (obj.TryGetComponent(out CustomGravity modifiedObj))
        {
            modifiedObj.SetGravity(-defaultGravity.transform.up);
        }
        
        if (obj.TryGetComponent(out CustomGravityPlayer modifiedPlayer))
        {
            modifiedPlayer.SetGravity(-defaultGravity.transform.up);
        }
    }

    private void OnTriggerExit(Collider obj)
    {
        if (!IsServer) return;
        Debug.Log($"Вышел: {obj.name}");
        if (obj.TryGetComponent(out CustomGravity customGravity) )
        {
            customGravity.ResetGravity();
        }
        if (obj.TryGetComponent(out CustomGravityPlayer player))
        {
            player.ResetGravity();
        }
    }
}
