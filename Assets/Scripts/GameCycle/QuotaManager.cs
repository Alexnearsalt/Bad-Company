using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Random = UnityEngine.Random;

public class QuotaManager : NetworkBehaviour
{
    [SerializeField] private float quotaTimer = 30f;
    [SerializeField] private List<ItemData> itemsList = new();
    [SerializeField] private int itemsCount = 3;
    [SerializeField] private List<ItemData> reqItems = new List<ItemData>();
    public readonly SyncVar<float> timer = new SyncVar<float>();
    public readonly SyncVar<List<ItemData>> collectedItems = new SyncVar<List<ItemData>>();
    //TODO: Задуматься о переносе UI в ивенты и/или Сделать отображение UI локально и прередавать только конечное время
    [SerializeField] private QuotaUI _quotaUI;
    [SerializeField] private QuotaDisplayer quotaDisplayer;
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;
    private Coroutine quotaCoroutine;
    
    
    private void OnEnable()
    {
        timer.OnChange += timerChanged;
    }

    private void OnDisable()
    {
        timer.OnChange -= timerChanged;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        StartQuota();
    }

    private void timerChanged(float prev, float next, bool asServer)
    {
        if (asServer)
            return;

        _quotaUI.SetTimer(next);
    }
    
    [Server]
    public void StartQuota()
    {
        collectedItems.Value = new List<ItemData>();
        if (quotaCoroutine != null)
            StopCoroutine(quotaCoroutine);
        timer.Value = quotaTimer;
        FormMandatoryItems();
        DisplayItems();
        quotaCoroutine = StartCoroutine(QuotaTimer());
    }

    private void FormMandatoryItems()
    {
        for (int i = 0; i < itemsCount; i++)
        {
            var index = Random.Range(0, itemsList.Count);
            reqItems.Add(itemsList[index]);
        }
    }

    private void DisplayItems()
    {
        quotaDisplayer.DisplayText(reqItems);
    }
    
    [Server]
    public void AddItem(ItemData itemData)
    {
        var items = new List<ItemData>(collectedItems.Value);
        items.Add(itemData);

        collectedItems.Value = items;
        Debug.Log("Added", itemData);
    }
    
    [Server]
    private IEnumerator QuotaTimer()
    {
        while (timer.Value > 0)
        {
            yield return new WaitForSeconds(1f);

            timer.Value--;
        }
        quotaCoroutine = null;
        ResultCheck();
        Debug.Log("QuotaFinished");
    }

    private void ResultCheck()
    {
        var containsAll = reqItems.All(x =>  collectedItems.Value.Contains(x));
        if (containsAll)
            // Debug.Log("Succass together");
            winCanvas.SetActive(true);
        else
            // Debug.Log("Ass");
            loseCanvas.SetActive(true);
    }

    public void StopQuota()
    {
        timer.Value = 1;
    }
}
