using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    private Vector3 gravityDirection;
    private Vector3 defaultGravity = new Vector3(0, -9.81f, 0);
    private float massObject; 
    private Coroutine flipPlayerCoroutine;
    private void Start()
    {
        defaultGravity = gravityDirection;
        massObject = player.mass;
    }
     private void FixedUpdate()
    {
        //if (!IsServer) return;
        player.AddForce(gravityDirection * massObject, ForceMode.Force);
    }
    [ServerRpc]
    public void SetGravity(Vector3 newGravity)
    {
        player.useGravity = false;
        
        gravityDirection = newGravity;
        FlipPlayer(gravityDirection);
        //player.rotation = Quaternion.Euler(gravityDirection);
        Debug.Log($"gravityDirection {gravityDirection} ");
    }

    public void ResetGravity()
    {
        gravityDirection = defaultGravity;
        player.useGravity = true;
    }

    private void FlipPlayer(Vector3 flipDirection)
    {
        var desiredUp  = -gravityDirection.normalized;
        var targetRotation = Quaternion.FromToRotation(player.transform.up, gravityDirection);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRotation, flipDirection.magnitude);
        //player.MoveRotation(Quaternion.Slerp(player.transform.rotation, targetRotation, 10f * Time.fixedDeltaTime));
        
    }
}