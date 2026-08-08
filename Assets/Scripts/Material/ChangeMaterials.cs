using System;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class ChangeMaterials : MonoBehaviour
{
    [SerializeField] private Mesh materials;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickedUp"))
        {
            ChangePrefab(other);
        }
    }

    private void ChangePrefab(Collider other)
    {
        
        var item =  other.gameObject.GetComponent<MeshFilter>();
        var rend =other.GetComponent<Renderer>(); 
        rend.material.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
        item.sharedMesh = materials;
    }
}