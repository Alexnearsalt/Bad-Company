using UnityEngine;
using FishNet.Object;


public class GravityZone : NetworkBehaviour
{
    [SerializeField] private GameObject defaultGravity;
    private Collider _currentZone;
    private float timeCounter = 1f;
    public float timeInside { get; private set; }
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
            if (timeInside > timeCounter)
            {
                objCustomGravityPlayer.RotationPlayer();
                timeInside = 0;
            }
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other != _currentZone) return;
        _currentZone = null;
        if (other.TryGetComponent(out CustomGravity customGravity))
        {
            isInside = false;
            customGravity.ResetGravity();
        }

        if (other.TryGetComponent(out CustomGravityPlayer player))
        {
            player.ResetGravity();
        }
    }
}