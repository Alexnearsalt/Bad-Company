using UnityEngine;
using FishNet.Object;


public class GravityZone : NetworkBehaviour
{
    [SerializeField] private GameObject defaultGravity;
    private Collider _currentZone;
    private float timeCoup = 6f;
    private float timeInside;
    private bool isInside;
    
    private void OnTriggerEnter(Collider other)
    {
        _currentZone = other;
        if (other.TryGetComponent(out CustomGravity objCustomGravity))
        {
            objCustomGravity.SetGravity(-defaultGravity.transform.up);
        }

        if (other.TryGetComponent(out CustomGravityPlayer objCustomGravityPlayer))
        { 
            objCustomGravityPlayer.SetGravity(defaultGravity.transform.up);
            timeInside = 0f;
            isInside = true;
        }
    }
    
    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out CustomGravityPlayer objCustomGravityPlayer))
        { 
            timeInside += Time.deltaTime;
            if (timeInside > timeCoup)
            {
                objCustomGravityPlayer.RotationPlayer();
                timeInside = 0;
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other != _currentZone) return;
        if (other.TryGetComponent(out CustomGravity customGravity))
        {
            _currentZone = null;
            isInside = false;
            customGravity.ResetGravity();
        }

        if (other.TryGetComponent(out CustomGravityPlayer player))
        {
            player.ResetGravityPlayer();
        }
    }
}