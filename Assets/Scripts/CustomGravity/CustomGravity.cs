using UnityEngine;
using FishNet.Object;

public class CustomGravity : NetworkBehaviour
{
    [SerializeField] private float forceGravity = 9.81f;
    [SerializeField] private Rigidbody obj;
    private Vector3 _gravityDirection;
    private Rigidbody _obj;
    private Vector3 _zeroGravity;

    private void Start()
    {
        _zeroGravity = Vector3.down;
        _gravityDirection = _zeroGravity;
        obj.useGravity = false;
    }

    private void FixedUpdate()
    {
        obj.AddForce(_gravityDirection * forceGravity, ForceMode.Acceleration);
    }

    public void SetGravity(Vector3 newGravity)
    {
        obj.useGravity = false;
        _gravityDirection = newGravity.normalized;
    }

    public void ResetGravity()
    {
        _gravityDirection = _zeroGravity;
        obj.useGravity = true;
    }
}