using System;
using UnityEngine;

public class TestPlayerInput : MonoBehaviour
{
    [SerializeField] private Machine _machine;
    [SerializeField] private ItemData steel;
    [SerializeField] private ItemData glass;

    // private void Update()
    // {
    //     if (Input.GetMouseButtonDown(0))
    //     {
    //         // 0 — индекс левой кнопки
    //         _machine.InputItem(steel);
    //     }
    //     if (Input.GetMouseButtonDown(1))
    //     {
    //         // 1 — индекс правой кнопки
    //         _machine.InputItem(glass);
    //     }
    // }
}
