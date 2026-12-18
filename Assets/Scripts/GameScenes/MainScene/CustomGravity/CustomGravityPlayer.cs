using System.Collections;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Serialization;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private float forceGravity = 9.81f;
    private float forceGravityDefault;
    private readonly float AlignSpeed = 2.5f;
    private Vector3 _gravityDirection;
    private Vector3 _zeroGravity;
    private Coroutine _rotateCoroutine;


    private void Start()
    {
        _zeroGravity = -player.transform.up;
        forceGravityDefault = forceGravity;
    }

    private void FixedUpdate()
    {
        player.AddForce(_gravityDirection.normalized * forceGravity, ForceMode.Acceleration);
    }

    //[ServerRpc]
    public void SetGravity(Vector3 newGravity)
    {
        player.useGravity = false;
        _gravityDirection = -newGravity;
        _rotateCoroutine = StartCoroutine(RotatePlayer());
    }

    public void ResetGravity()
    {
        if (_rotateCoroutine != null) StopCoroutine(_rotateCoroutine);
    }

    private IEnumerator RotatePlayer()
    {
        var delta = Quaternion.FromToRotation(player.transform.up, -_gravityDirection.normalized);
        var targetRotation = delta * player.transform.rotation;

        if (AngleY(player.transform.rotation, targetRotation) < 0.1f)
        {
            yield return null;
            yield break;
        }

        while (AngleY(player.transform.rotation, targetRotation) > 0.1f)
        {
            var angleRotate = Quaternion.RotateTowards(player.rotation, targetRotation, AlignSpeed);
            player.MoveRotation(angleRotate);
            yield return new WaitForFixedUpdate();
        }

        player.MoveRotation(targetRotation);
    }

    private float GetYaw(Quaternion rotation)
    {
        var forward = rotation * Vector3.forward;
        forward.y = 0;
        return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
    }

    private float AngleY(Quaternion a, Quaternion b)
    {
        return Mathf.Abs(Mathf.DeltaAngle(GetYaw(a), GetYaw(b)));
    }

    public void RotationPlayer() => StartCoroutine(RotatePlayer());
}