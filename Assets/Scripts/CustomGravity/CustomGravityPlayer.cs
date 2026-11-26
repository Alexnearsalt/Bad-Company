using UnityEngine;
using FishNet.Object;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private float forceGravity = 2f;
    private Vector3 gravityDirection;
    private Vector3 defaultGravity = new Vector3(0, -9.81f, 0);
    private float massObject;
    private Coroutine flipPlayerCoroutine;
    private float alignSpeed = 10f;

    private void Start()
    {
        defaultGravity = gravityDirection;
        massObject = player.mass;
    }

    private void FixedUpdate()
    {
        player.AddForce(gravityDirection * forceGravity, ForceMode.Force);
    }

    [ServerRpc]
    public void SetGravity(Vector3 newGravity)
    {
        player.useGravity = false;
        FlipPlayer(newGravity);
        gravityDirection = -newGravity;
    }

    public void ResetGravity()
    {
        gravityDirection = defaultGravity;
        FlipPlayer(gravityDirection);
        player.useGravity = true;
    }

    private void FlipPlayer(Vector3 flipDirection)
    {
        var targetUp = flipDirection.normalized;
        var targetForward = Vector3.ProjectOnPlane(player.transform.forward, targetUp);

        if (targetForward.sqrMagnitude < 0.0001f)
        {
            targetForward = Vector3.ProjectOnPlane(player.transform.right, targetUp);
            if (targetForward.sqrMagnitude < 0.0001f)
                targetForward = Vector3.ProjectOnPlane(Vector3.forward, targetUp);
        }

        targetForward.Normalize();
        var targetRotation = Quaternion.LookRotation(targetForward, targetUp);
        player.MoveRotation(Quaternion.Slerp(player.rotation, targetRotation, alignSpeed));
    }
}