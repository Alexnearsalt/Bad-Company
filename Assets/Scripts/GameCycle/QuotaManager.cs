using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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
    [SerializeField] private QuotaUI _quotaUI;
    [SerializeField] private QuotaDisplayer quotaDisplayer;
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;
    private Coroutine quotaCoroutine;

    //TODO: Поменять когда будет полноценный игровой цикл
    public override void OnStartServer()
    {
        base.OnStartServer();
        StartQuota();
    }

    private void OnEnable()
    {
        timer.OnChange += TimeChanged;
    }

    private void OnDisable()
    {
        timer.OnChange -= TimeChanged;
    }
    
    private void TimeChanged(float prev, float next, bool asserver)
    {
        _quotaUI.DisplayTime(next);
    }
    
    [Server]
    public void StartQuota()
    {
        // var time = CheckGlobalTime();
        // time = time.AddSeconds(quotaTimer);
        
        collectedItems.Value = new List<ItemData>();
        if (quotaCoroutine != null)
            StopCoroutine(quotaCoroutine);
        timer.Value = quotaTimer;
        // _quotaUI.SetTimer(time);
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
        _quotaUI.StopTimer();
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
    
    // DateTime CheckGlobalTime()
    // {
    //     var www = new WWW("https://google.com");
    //     while (!www.isDone && www.error == null)
    //         Thread.Sleep(1);
    //
    //     var str = www.responseHeaders["Date"];
    //     DateTime dateTime;
    //
    //     if (!DateTime.TryParse(str, out dateTime))
    //         return DateTime.MinValue;
    //
    //     return dateTime.ToUniversalTime();
    // }
}
