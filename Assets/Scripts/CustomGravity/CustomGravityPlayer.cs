using System.Collections;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Serialization;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private float forceGravity = 9.81f;
    private readonly float AlignSpeed = 40f;
    private Vector3 _gravityDirection;
    private Vector3 _zeroGravity;
    private Coroutine _rotateCoroutine;

    private void Start()
    {
        _zeroGravity = -player.transform.up;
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
        _rotateCoroutine = StartCoroutine(RotatePlayer(_gravityDirection));
    }

    public void ResetGravity()
    {
        _gravityDirection = _zeroGravity;
        StopCoroutine(_rotateCoroutine);
        player.useGravity = true;
    }

    private IEnumerator RotatePlayer(Vector3 flipDirection)
    {
        var delta = Quaternion.FromToRotation(player.transform.up, -flipDirection.normalized);
        var targetRotation = delta * player.transform.rotation;

        while (Quaternion.Angle(player.transform.rotation, targetRotation) > 0.1f)
        {
            var angleRotate =
                Quaternion.RotateTowards(player.rotation, targetRotation, AlignSpeed * Time.deltaTime);
            player.MoveRotation(angleRotate);
            yield return new WaitForFixedUpdate();
        }
        player.MoveRotation(targetRotation);
    }
}