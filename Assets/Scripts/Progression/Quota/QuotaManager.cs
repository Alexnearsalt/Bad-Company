using System;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private int roundsCount = 4;
    [SerializeField] private float roundDuration = 60f;
    [SerializeField] private RecipeDisplayer recipeDisplayer;
    //UI
    [SerializeField] private QuotaUI _quotaUI;
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private GameObject loseCanvas;
    //audio
    [SerializeField] private AudioSource roundAudioSource;
    [SerializeField] private AudioClip roundSuccessClip;
    
    private int[] assignedRecipes;
    private int currentRound;
    private int currentRecipeIndex = -1;
    private ItemData currentRecipeResult;
    private float roundEndTime;
    private bool quotaStarted;
    private bool roundRunning;

    private Coroutine roundCoroutine;
    private Coroutine clientTimerCoroutine;


    public readonly SyncVar<List<ItemData>> collectedItems = new SyncVar<List<ItemData>>();

    public override void OnStartServer()
    {
        base.OnStartServer();

        recipeDisplayer.RecipesReady += OnRecipesReady;
        if (recipeDisplayer.IsReady)
            StartQuota();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (IsServerInitialized)
        {
            if (roundRunning)
                StartClientTimer(Mathf.Max(0f, roundEndTime - Time.time));
        }
        else
        {
            RequestTimerServerRpc();
        }
    }
    
    private void OnDisable()
    {
        recipeDisplayer.RecipesReady -= OnRecipesReady;
    }

    private void OnRecipesReady()
    {
        if (!IsServerInitialized || quotaStarted)
            return;

        StartQuota();
    }

    [Server]
    public void StartQuota()
    {
        if (quotaStarted)
            return;
        if (roundCoroutine != null)
        {
            StopCoroutine(roundCoroutine);
            roundCoroutine = null;
        }
        collectedItems.Value = new List<ItemData>();
        recipeDisplayer.SetQuotaControl(true);
        assignedRecipes = new int[roundsCount];
        currentRound = 0;
        currentRecipeIndex = -1;
        currentRecipeResult = null;
        quotaStarted = true;

        StartNextRound();
    }
    
    [Server]
    private void StartNextRound()
    {
        if (!quotaStarted)
            return;

        if (currentRound >= roundsCount)
        {
            FinishQuota(true);
            return;
        }
        currentRecipeIndex = Random.Range(0, recipeDisplayer.RecipeCount);
        recipeDisplayer.TryGetRecipeResult(currentRecipeIndex, out currentRecipeResult);
        recipeDisplayer.ShowRecipe(currentRecipeIndex);
        assignedRecipes[currentRound] = currentRecipeIndex;
        PublishQuota(currentRound);
        currentRound++;
        StartRoundTimer();

        Debug.Log($"Начался раунд {currentRound}/{roundsCount}. Индекс рецепта: {currentRecipeIndex}.");
    }

    private void PublishQuota(int completed)
    {
        var current = new int[Mathf.Min(completed + 1, roundsCount)];
        Array.Copy(assignedRecipes, current, current.Length);
        DisplayQuotaObserversRpc(current, completed);
    }

    [ObserversRpc(BufferLast = true)]
    private void DisplayQuotaObserversRpc(int[] recipes, int completed)
    {
        _quotaUI.DisplayQuota(recipeDisplayer, recipes, completed, roundsCount);
    }

    [Server]
    private void StartRoundTimer()
    {
        if (roundCoroutine != null)
            StopCoroutine(roundCoroutine);

        roundEndTime = Time.time + roundDuration;
        roundRunning = true;
        
        StartRoundTimerObserversRpc(roundDuration);
        roundCoroutine = StartCoroutine(RoundTimer());
    }

    [ObserversRpc]
    private void StartRoundTimerObserversRpc(float remaining)
    {
        StartClientTimer(remaining);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestTimerServerRpc(NetworkConnection conn = null)
    {
        var remaining = roundRunning
            ? Mathf.Max(0f, roundEndTime - Time.time)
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
        StopClientTimer();
        clientTimerCoroutine = StartCoroutine(ClientTimer(remaining));
    }

    private void StopClientTimer()
    {
        if (clientTimerCoroutine == null)
            return;

        StopCoroutine(clientTimerCoroutine);
        clientTimerCoroutine = null;
    }

    private IEnumerator ClientTimer(float remaining)
    {
        while (remaining > 0f)
        {
            _quotaUI.DisplayTime(Mathf.CeilToInt(remaining));

            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }
        _quotaUI.DisplayTime(0);
        clientTimerCoroutine = null;
    }

    [ObserversRpc]
    private void StopRoundTimerObserversRpc()
    {
        StopClientTimer();
        _quotaUI.StopTimer();
    }
    
    [Server]
    public bool SubmitRecipe(ItemData submittedResult)
    {
        if (!quotaStarted || !roundRunning)
            return false;
        
        if (Time.time >= roundEndTime)
        {
            FinishQuota(false);
            return false;
        }

        if (submittedResult != currentRecipeResult)
        {
            Debug.Log("Передан неправильный продукт. Раунд продолжается.", this);
            return false;
        }

        CompleteRound();
        return true;
    }

    [Server]
    private void CompleteRound()
    {
        if (!roundRunning)
            return;

        roundRunning = false;
        PlayRoundSuccessSoundObserversRpc();

        if (roundCoroutine != null)
        {
            StopCoroutine(roundCoroutine);
            roundCoroutine = null;
        }
        if (currentRound >= roundsCount)
        {
            PublishQuota(currentRound);
            FinishQuota(true);
            return;
        }
        StartNextRound();
    }
    
    [ObserversRpc]
    private void PlayRoundSuccessSoundObserversRpc()
    {
        roundAudioSource.PlayOneShot(roundSuccessClip);
    }

    [Server]
    private IEnumerator RoundTimer()
    {
        while (roundRunning && Time.time < roundEndTime)
            yield return null;
        roundCoroutine = null;
        if (roundRunning)
            FinishQuota(false);
    }

    [Server]
    private void FinishQuota(bool success)
    {
        if (!quotaStarted)
            return;

        quotaStarted = false;
        roundRunning = false;
        currentRecipeResult = null;

        if (roundCoroutine != null)
        {
            StopCoroutine(roundCoroutine);
            roundCoroutine = null;
        }

        StopRoundTimerObserversRpc();
        DisplayResultObserversRpc(success);
        StartCoroutine(QuotaEndLogic());
    }

    [ObserversRpc]
    private void DisplayResultObserversRpc(bool success)
    {
        if (success)
        {
            progress.Data.finishedQuota += 1;
            winCanvas.SetActive(true);
        }
        else
        {
            progress.Data.finishedQuota = 0;
            loseCanvas.SetActive(true);
        }
    }

    private IEnumerator QuotaEndLogic()
    {
        yield return new WaitForSeconds(10f);
        session.GoToHub();
    }
    
    [Server]
    public void AddItem(ItemData itemData)
    {
        var items = new List<ItemData>(collectedItems.Value);
        items.Add(itemData);
        collectedItems.Value = items;
        Debug.Log("Added", itemData);
    }

    [ServerRpc(RequireOwnership = false)]
    public void StopQuota()
    {
        if (roundRunning)
            roundEndTime = Time.time + 1f;
    }
}
