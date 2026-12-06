using UnityEngine;
using FishNet.Object;


public class GravityZone : NetworkBehaviour
{
    [SerializeField] private GameObject defaultGravity;
    
    private void OnTriggerEnter(Collider obj)
    {
        
        if (obj.TryGetComponent(out CustomGravity objCustomGravity))
        {
            objCustomGravity.SetGravity(-defaultGravity.transform.up);
        }

        if (obj.TryGetComponent(out CustomGravityPlayer objCustomGravityPlayer))
        { 
            objCustomGravityPlayer.SetGravity(defaultGravity.transform.up);
        }
    }
    /// 
    /// Если использовать OnTriggerStay, то нужно в CustomGravityPlayer сделать флаги,
    /// чтобы скрипт не пылтался все время поворачивать перса
    /// 
     
    //private void OnTriggerStay(Collider obj)
    //{
   //     if (obj.TryGetComponent(out CustomGravityPlayer objCustomGravityPlayer))
   //     { 
    //        //objCustomGravityPlayer.SetGravity(defaultGravity.transform.up);
    //    }
   // }
    
    private void OnTriggerExit(Collider obj)
    {
        if (obj.TryGetComponent(out CustomGravity customGravity))
        {
            customGravity.ResetGravity();
        }

        if (obj.TryGetComponent(out CustomGravityPlayer player))
        {
            player.ResetGravity();
        }
    }
}