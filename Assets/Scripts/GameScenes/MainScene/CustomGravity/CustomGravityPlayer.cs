using System.Collections;
using UnityEngine;
using FishNet.Object;
using UnityEngine.Serialization;

public class CustomGravityPlayer : NetworkBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private float forceGravity = 9.81f;
    private float forceGravityDefault;
    private Vector3 gravityDirection;
    private Vector3 _zeroGravity;
    private Coroutine _rotateCoroutine;
    private readonly float аlignSpeed = 180f;
    private float groundCheckDistance = 4f;
    private bool isAligning;
    private GravityZone currentZone;
    private int zonesInsideCount;

    private void Start()
    {
        _zeroGravity = -player.transform.up;
        forceGravityDefault = forceGravity;
    }

    private void FixedUpdate()
    {
        if (isAligning) return;
        if (Physics.Raycast(player.position, gravityDirection.normalized, out RaycastHit hit, groundCheckDistance))
            player.AddForce(-hit.normal * forceGravity, ForceMode.Acceleration);
    }

    //[ServerRpc]
    public void SetGravityPlayer(Vector3 newGravity)
    {
        if (_rotateCoroutine != null)
        {
            StopCoroutine(_rotateCoroutine);
            _rotateCoroutine = null;
        }

        player.useGravity = false;
        gravityDirection = newGravity;
        _rotateCoroutine = StartCoroutine(RotatePlayer(-gravityDirection));
    }

    private void ResetGravityPlayer()
    {
        if (_rotateCoroutine != null) StopAllCoroutines();
        player.useGravity = true;
    }

    private IEnumerator RotatePlayer(Vector3 vectorGravityZone)
    {
        var vectorZone =  vectorGravityZone.normalized;
        var deltaAngle  = Quaternion.FromToRotation(player.transform.up, vectorZone);
        var angleToRotate = deltaAngle * player.transform.rotation;
        while (Quaternion.Angle(player.transform.rotation, angleToRotate) > 0.1f)
        {
            var angleBefore = Quaternion.Angle(player.rotation, angleToRotate);
            var angleRotate = Quaternion.RotateTowards(player.rotation, angleToRotate, аlignSpeed * Time.fixedDeltaTime);
            player.MoveRotation(angleRotate);
            yield return new WaitForFixedUpdate();
        }
        player.transform.rotation = angleToRotate;
    }
    private bool IsPlayerAligned(Vector3 targetUp, float maxAngle = 5f)
    {
        return Vector3.Angle(player.transform.up, targetUp.normalized) <= maxAngle;
    }
    public void EnterZone(GravityZone zone, Vector3 newGravity)
    {
        zonesInsideCount++;
        currentZone = zone;
        SetGravityPlayer(newGravity);
    }

    public void ExitZone(GravityZone zone)
    {
        if (zone != currentZone) return;

        zonesInsideCount--;
        if (zonesInsideCount <= 0)
        {
            zonesInsideCount = 0;
            currentZone = null;
            ResetGravityPlayer();
        }
    }
}