using System.Collections.Generic;
using UnityEngine;

public class RecipeCipher : MonoBehaviour
{
    //Для каждого станка свой менеджер. Нужно будет добавить все
    [SerializeField] private RecipeManger _recipeManger; 
    [SerializeField] private List<ItemData> items;

    private Dictionary<ItemData, int> itemPict;
    private List<int> indexes;
    private List<string> recipes;
    private List<string> materials;
    private List<string> machine;
    
    
}
