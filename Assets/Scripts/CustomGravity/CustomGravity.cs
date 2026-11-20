using UnityEngine;
using FishNet.Object;

public class CustomGravity : NetworkBehaviour
{
    [SerializeField] private Vector3 gravityDirection = new Vector3(0, -9.81f, 0);
    private Rigidbody obj;
    private Vector3 defaultGravity;
    private float massObject; 

    private void Start()
    {
        obj = this.GetComponent<Rigidbody>();
        obj.useGravity = false;
        defaultGravity = gravityDirection;
        massObject = obj.mass;
    }

    private void FixedUpdate()
    {
        obj.AddForce(gravityDirection * massObject, ForceMode.Force);
    }

    public void SetGravity(Vector3 newGravity)
    {
        obj.useGravity = false;
        gravityDirection = newGravity;
        //Debug.Log($"gravityDirection {gravityDirection} ");
    }

    public void ResetGravity()
    {
        gravityDirection = new Vector3(0, 0, 0);
        obj.useGravity = true;
    }
}