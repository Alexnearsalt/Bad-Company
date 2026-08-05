using UnityEngine;
using FishNet.Object;
using Unity.Cinemachine;

public class ActiveCamera : NetworkBehaviour
{
    [SerializeField] private CinemachineCamera _cinemachineCamera;

    public override void OnStartClient()
    {
        _cinemachineCamera.enabled = IsOwner;
    }
}
