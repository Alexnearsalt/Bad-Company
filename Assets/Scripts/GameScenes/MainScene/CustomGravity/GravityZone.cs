using System;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;


public class GravityZone : NetworkBehaviour
{
    [SerializeField] private GameObject defaultGravity;

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CustomGravity objCustomGravity))
        {
            objCustomGravity.SetGravity(-defaultGravity.transform.up);
        }

        if (other.TryGetComponent(out CustomGravityPlayer player))
            player.EnterZone(this, -defaultGravity.transform.up);
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out CustomGravity customGravity))
        {
            customGravity.ResetGravity();
        }
    
        if (other.TryGetComponent(out CustomGravityPlayer player))
            player.ExitZone(this);
    }
}