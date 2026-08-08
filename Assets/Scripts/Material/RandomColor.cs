using UnityEngine;
using FishNet.Object;

public class RandomColor : NetworkBehaviour
{
    private Renderer rend;
    private void Start()
    {
        var rend = GetComponent<Renderer>(); 
        rend.material.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
    }
}
