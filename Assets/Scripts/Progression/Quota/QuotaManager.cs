using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class QuotaManager : NetworkBehaviour
{
    [Inject] private NetworkSession session;
    [Inject] private ProgressManager progress;
    [SerializeField] private float quotaTimer = 30f;
    [SerializeField] private List<ItemData> itemsList = new();
    [SerializeField] private int itemsCount = 3;
    [SerializeField] private List<ItemData> reqItems = new List<ItemData>();
    private float quotaEndTime;
    private bool quotaRunning;
    private Coroutine clientTimerCoroutine;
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

    public override void OnStartClient()
    {
        base.OnStartClient();
        
        if (base.IsServerInitialized)
        {
            if (quotaRunning)
                StartClientTimer(quotaEndTime - Time.time);
        }
        else
        {
            RequestTimerServerRpc();
        }
    }
    
    [Server]
    public void StartQuota()
    {
        // var time = CheckGlobalTime();
        // time = time.AddSeconds(quotaTimer);
        
        collectedItems.Value = new List<ItemData>();
        if (quotaCoroutine != null)
            StopCoroutine(quotaCoroutine);
        quotaEndTime = Time.time + quotaTimer;
        quotaRunning = true;
        // _quotaUI.SetTimer(time);
        FormMandatoryItems();
        DisplayItems();
        quotaCoroutine = StartCoroutine(QuotaTimer());
    }
    
    [ServerRpc(RequireOwnership = false)]
    private void RequestTimerServerRpc(NetworkConnection conn = null)
    {
        float remaining = quotaRunning
            ? Mathf.Max(0f, quotaEndTime - Time.time)
            : 0f;
        SendTimerTargetRpc(conn, remaining);
    }

    [TargetRpc]
    private void SendTimerTargetRpc(NetworkConnection conn, float remaining)
    {
        StartClientTimer(remaining);
    }

    private void StartClientTimer(float remaining)
    {
        if (clientTimerCoroutine != null)
            StopCoroutine(clientTimerCoroutine);
        clientTimerCoroutine = StartCoroutine(ClientTimer(remaining));
    }

    private IEnumerator ClientTimer(float remaining)
    {
        while (remaining > 0f)
        {
            _quotaUI?.DisplayTime(Mathf.CeilToInt(remaining));

            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }
        _quotaUI?.DisplayTime(0);
        clientTimerCoroutine = null;
    }

    private void FormMandatoryItems()
    {
        for (int i = 0; i < itemsCount; i++)
        {
            var index = Random.Range(0, itemsList.Count);
            reqItems.Add(itemsList[index]);
        }
    }

    [Client]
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
        while (Time.time < quotaEndTime)
            yield return null;

        quotaRunning = false;
        quotaCoroutine = null;

        ResultCheck();
        Debug.Log("QuotaFinished");
    }

    [Server]
    private void ResultCheck()
    {
        _quotaUI.StopTimer();
        var containsAll = reqItems.All(x =>  collectedItems.Value.Contains(x));
        DisplayResult(containsAll);
        StartCoroutine(QuotaEndLogic());
    }
    [Client]
    private void DisplayResult(bool res)
    {
        if (res)
            // Debug.Log("Succass together");
        {
            progress.Data.finishedQuota += 1;
            winCanvas.SetActive(true);
        }
            
        else
        {
            // Debug.Log("Ass");
            progress.Data.finishedQuota = 0;
            loseCanvas.SetActive(true);
        }
    }

    private IEnumerator QuotaEndLogic()
    {
        yield return new WaitForSeconds(10f);
        session.GoToHub();
    }
    
    [ServerRpc(RequireOwnership = false)]
    public void StopQuota()
    {
        if (quotaRunning)
            quotaEndTime = Time.time + 1f;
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
