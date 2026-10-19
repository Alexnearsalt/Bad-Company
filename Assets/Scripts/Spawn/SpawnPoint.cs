using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public Vector3 Position  { get; private set; }
    private void Start()
    {
        var position = GetComponent<Transform>().position;
        Position = position;
    }
}