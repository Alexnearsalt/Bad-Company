using System;
using FishNet.Object;
using UnityEngine;

public class MaterialObject : NetworkBehaviour
{
    [SerializeField] private Material changeMaterial;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Mesh originalRenderer;
    [SerializeField] private Mesh changeMaterialRenderer;
    
    public void ChangeMaterialZoneEnter(Collider other)
    {
        /*
        MeshFilter meshFilter = other.gameObject.GetComponent<MeshFilter>();
        if (meshFilter != null)
        {
            meshFilter.mesh = originalRenderer; // Меняем геометрию
        }
        */
        other.GetComponent<Renderer>().material.color = originalMaterial.color;
    }

    public void ChangeMaterialZoneExit(Collider other)
    {
        /*
        MeshFilter meshFilter = other.gameObject.GetComponent<MeshFilter>();
        if (meshFilter != null)
        {
            meshFilter.mesh = changeMaterialRenderer; // Меняем геометрию
        } 
        */
        other.GetComponent<Renderer>().material.color = changeMaterial.color;
    }

    /*
    [SerializeField] private ChangeMaterialZone changeMaterialZone;

    private void OnEnable()
    {
        changeMaterialZone.OnChangeMaterialEnter += ChangeMaterialZoneEnter;
        changeMaterialZone.OnChangeMaterialExit += ChangeMaterialZoneEnter;
    }

    private void OnDisable()
    {
        changeMaterialZone.OnChangeMaterialEnter -= ChangeMaterialZoneEnter;
        changeMaterialZone.OnChangeMaterialExit -= ChangeMaterialZoneEnter;
    }
    Почему не работет?
    */
}