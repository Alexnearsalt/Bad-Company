using System;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Random = UnityEngine.Random;

public class RecipeCipher : NetworkBehaviour
{
    [SerializeField] private List<RecipeManger> _recipeMangers; 
    [SerializeField] private List<ItemData> items;

    private Dictionary<ItemData, int> itemPict;
    private Dictionary<RecipeManger, int> machinePict;
    private List<int> indexes;
    private int imagesCount = 16;//Количество спрайтов в EmojiOne
    private readonly SyncVar<bool> cipherReady = new();
    
    private readonly SyncList<int> syncItemIndexes = new();
    private readonly SyncList<int> syncMachineIndexes = new();

    [SerializeField] private List<string> itemsText = new List<string>();
    [SerializeField] private List<string> machineText = new List<string>();
    private readonly SyncList<string> syncItemsText = new();
    private readonly SyncList<string> syncMachineText = new();
    public List<string> ItemsText => itemsText;
    public List<string> MachineText => machineText;

    public event Action RecipesCiphered;
    public event Action<List<string>> ItemsCiphered;
    public event Action<List<string>> MachinesCiphered;
    
    public List<RecipeManger> RecipeManagers => _recipeMangers;

    public override void OnStartServer()
    {
        base.OnStartServer();

        BuildDicts();
        Cipher();
    }
    
    private void OnEnable()
    {
        cipherReady.OnChange += OnCipherReady;
    }

    private void OnDisable()
    {
        cipherReady.OnChange -= OnCipherReady;
    }

    private void OnCipherReady(bool prev, bool next, bool asServer)
    {
        if (!next)
            return;
        
        if (!asServer)
            BuildClientDicts();

        RecipesCiphered?.Invoke();
        ItemsCiphered?.Invoke(syncItemsText.ToList());
        MachinesCiphered?.Invoke(syncMachineText.ToList());
    }

    private void BuildDicts()
    {
        itemPict = new Dictionary<ItemData, int>();
        machinePict = new Dictionary<RecipeManger, int>();

        foreach (var item in items)
        {
            itemPict.Add(item, 0);
        }
        foreach (var recipe in _recipeMangers)
        {
            machinePict.Add(recipe, 0);
        }
    }

    private void ResetIndexes()
    {
        indexes = new List<int>();
        for (int i = 0; i < imagesCount; i++)
        {
            indexes.Add(i);
        }
    }
    
    public int GetItemSpriteIndex(ItemData item)
    {
        return itemPict[item];
    }

    public int GetMachineSpriteIndex(RecipeManger machine)
    {
        return machinePict[machine];
    }
    
    private void BuildClientDicts()
    {
        itemPict = new Dictionary<ItemData, int>();
        machinePict = new Dictionary<RecipeManger, int>();

        for (var i = 0; i < items.Count; i++)
            itemPict.Add(items[i], syncItemIndexes[i]);

        for (var i = 0; i < _recipeMangers.Count; i++)
            machinePict.Add(_recipeMangers[i], syncMachineIndexes[i]);
    }
    
    private void Cipher()
    {
        ResetIndexes();
        foreach (var key in itemPict.Keys.ToList())
        {
            var index = Random.Range(0, indexes.Count);
            itemPict[key] = indexes[index];
            indexes.RemoveAt(index);
        }

        foreach (var key in machinePict.Keys.ToList())
        {
            var index = Random.Range(0, indexes.Count);
            machinePict[key] = indexes[index];
            indexes.RemoveAt(index);
        }
        Debug.Log("ciphered");

        syncItemIndexes.Clear();
        syncMachineIndexes.Clear();

        foreach (var item in items)
            syncItemIndexes.Add(itemPict[item]);

        foreach (var machine in _recipeMangers)
            syncMachineIndexes.Add(machinePict[machine]);
        
        FormItemsText();
        FormMachineText();
        
        syncItemsText.Clear();
        syncMachineText.Clear();

        foreach (var text in itemsText)
            syncItemsText.Add(text);

        foreach (var text in machineText)
            syncMachineText.Add(text);
        
        cipherReady.Value = true;
    }

    private void FormItemsText()
    {
        itemsText.Clear();
        foreach (var dictItem in itemPict)
        {
            var itemData = dictItem.Key;
            var text = $"{itemData.itemLocName.GetLocalizedString()} = <sprite index={itemPict[itemData]}>";
            itemsText.Add(text);
        }
    }

    private void FormMachineText()
    {
        machineText.Clear();
        foreach (var dictItem in machinePict)
        {
            var machineData = dictItem.Key;
            var text = $"{machineData.MachineName} = <sprite index={machinePict[machineData]}>";
            machineText.Add(text);
        }
    }
}
