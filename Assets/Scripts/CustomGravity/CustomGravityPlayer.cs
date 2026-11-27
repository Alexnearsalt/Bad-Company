using UnityEngine;
using FishNet.Object;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private float forceGravity = 9.81f;
    private float alignSpeed = 10f;
    private Vector3 gravityDirection;
    private Vector3 _zeroGravity;
    

    private void Start()
    {
        _zeroGravity = -player.transform.up;
    }

    private void FixedUpdate()
    {
        player.AddForce(gravityDirection.normalized * forceGravity, ForceMode.Acceleration);
    }

    //[ServerRpc]
    public void SetGravity(Vector3 newGravity)
    {
        player.useGravity = false;
        gravityDirection = -newGravity;
        FlipPlayer(gravityDirection);
    }

    public void ResetGravity()
    {
        gravityDirection = _zeroGravity;
        FlipPlayer(gravityDirection);
        player.useGravity = true;
    }

    private void FlipPlayer(Vector3 flipDirection)
    {
        var targetUp = -flipDirection.normalized;
        var targetRotation = Quaternion.FromToRotation(player.transform.up, targetUp);
        player.MoveRotation(targetRotation * player.transform.rotation);
    }
}