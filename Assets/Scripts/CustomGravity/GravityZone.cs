using UnityEngine;
using FishNet.Object;

public class GravityZone : NetworkBehaviour
{
    
    [SerializeField] private  Vector3 zoneGravity;
    [SerializeField] private  GameObject defaultGravity;

    private void OnTriggerEnter(Collider obj)
    {
        if (obj.TryGetComponent(out CustomGravity customGravity))
        {
            customGravity.SetGravity(defaultGravity.transform.up);   
        }
        //Debug.Log($"Вошел{obj.name}");
    }

    private void OnTriggerExit(Collider obj)
    {
        if (obj.TryGetComponent(out CustomGravity customGravity))
        {
            customGravity.ResetGravity();
        }
        //Debug.Log($"Вышел{obj.name}");
    }
}
