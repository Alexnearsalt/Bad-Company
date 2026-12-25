using FishNet.CodeGenerating;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemID;
    // public string itemNameRU;
    // public string itemNameEN;
    [ExcludeSerialization]
    public LocalizedString itemLocName;
    public GameObject prefab;
    public int price;
    [ExcludeSerialization]
    public Sprite recipeIcon;
}
