using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MachineRecipe", menuName = "Scriptable Objects/MachineRecipe")]
public class MachineRecipe : ScriptableObject
{
    public List<ItemData> neededItems;
    public ItemData resultItem;
}
