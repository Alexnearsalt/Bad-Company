using UnityEngine;
using FishNet.Object;

public class PickUpObjects : NetworkBehaviour
{
    [SerializeField] GameObject cinemachineCamera;
    [SerializeField] private float pickupDistance = 15;
    
    private GameObject firstObject;
    private bool isPickedUp;


    public void OnPickedUp()
    {
        RaycastHit hit;
        if (Physics.Raycast(cinemachineCamera.transform.position, cinemachineCamera.transform.forward, out hit,
                pickupDistance))
        {
            if (hit.transform.tag == "PickedUp")
            {
                if (isPickedUp) Drop();
                firstObject = hit.transform.gameObject;
                firstObject.GetComponent<Rigidbody>().isKinematic = true;
                firstObject.transform.parent = transform;
                firstObject.transform.position = Vector3.zero;
                //firstObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                isPickedUp = true;
            }
        }
    }

    public void Drop()
    {
        firstObject.transform.parent = null;
        firstObject.GetComponent<Rigidbody>().isKinematic = false;
        isPickedUp = false;
        firstObject = null;
    }
}