using System;
using FishNet.Object;
using UnityEngine;

public class ProgressTest : NetworkBehaviour
{
    private void Update()
    {
        CheckPress();
    }

    private void CheckPress()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            ProgressManager.Instance.AddMoney(100);
        }
    }
}
