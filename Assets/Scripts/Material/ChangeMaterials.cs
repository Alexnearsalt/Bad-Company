using System;
using System.Collections;
using FishNet.Object;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class ChangeMaterials : NetworkBehaviour
{
    [SerializeField] private GameObject[] list1;
    [SerializeField] private Material materials;
    [SerializeField] private Mesh materialsMesh;
    private Coroutine changeMeshCoroutine;

    private void Start()
    {
        
    }
    
 
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickedUp"))
        {
            ChangePrefab(other);
        }
    }
    

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
           

        }
    }

    [Client]
    private void ChangePrefab()
    {
        foreach (var item in list1)
        {
            changeMeshCoroutine = StartCoroutine(ChangeMeshCoroutine(item));
        }
    }
    

    private IEnumerator ChangeMeshCoroutine(GameObject item)
    {
        item.gameObject.GetComponent<MeshRenderer>().material = materials;
        yield return null;
    }

    private void ChangePrefab(Collider other)
    {
        
        //var item =  other.gameObject.GetComponent<MeshFilter>();
        var rend = other.GetComponent<Renderer>(); 
        rend.material.color = Color.gray4;
        //item.sharedMesh = materialsMesh;
    }
}
