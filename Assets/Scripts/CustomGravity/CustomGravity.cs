using UnityEngine;
using FishNet.Object;

public class CustomGravity : NetworkBehaviour
{
    [SerializeField] private float forceGravity = 1.5f;
    private Vector3 _gravityDirection;
    private Rigidbody _obj;
    private readonly Vector3 _zeroGravity;

    private void Start()
    {
        _obj = GetComponent<Rigidbody>();
        _obj.useGravity = false;
    }

    private void FixedUpdate()
    {
        _obj.AddForce(_gravityDirection * forceGravity, ForceMode.Force);
    }

    public void SetGravity(Vector3 newGravity)
    {
        _obj.useGravity = false;
        _gravityDirection = newGravity;
    }

    public void ResetGravity()
    {
        _gravityDirection = _zeroGravity;
        _obj.useGravity = true;
    }
}