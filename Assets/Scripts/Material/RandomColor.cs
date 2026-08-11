using UnityEngine;
using FishNet.Object;

public class RandomColor : NetworkBehaviour
{
    private void Start()
    {
        GetComponent<Renderer>().material.color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
    }
}