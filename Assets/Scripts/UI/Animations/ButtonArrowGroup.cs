using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonArrowGroup : MonoBehaviour
{
    [SerializeField] private RectTransform arrowPrefab;
    [SerializeField] private Vector2 shift = new Vector2(14f, 0f);
    [SerializeField] private float gap = 12f;
    [SerializeField] private bool arrowOnRight;
    [SerializeField] private float halfPeriod = 0.45f;
    [SerializeField] private float fadeTime = 0.12f;
    [SerializeField] private bool reactToSelection;

    private sealed class Arrow
    {
        public RectTransform Root;
        public CanvasGroup Group;
        public TMP_Text Label;
        public Vector2 BasePos;
        public Tween Move;
        public Tween Fade;
    }

    private readonly Dictionary<HoverArrow, Arrow> arrows = new();
    private readonly Dictionary<HoverArrow, System.Action<bool>> handlers = new();

    private void Awake()
    {
        foreach (var selectable in GetComponentsInChildren<Selectable>(true))
            Register(selectable);
    }

    public void Register(Selectable selectable)
    {
        var relay = selectable.GetComponent<HoverArrow>();
        if (relay == null)
            relay = selectable.gameObject.AddComponent<HoverArrow>();
        if (arrows.ContainsKey(relay))
            return;
        relay.ReactToSelection = reactToSelection;
        var arrow = CreateArrow(selectable);
        arrows.Add(relay, arrow);
        Action<bool> handler = hovered =>
        {
            if (hovered && selectable.IsInteractable())
                Show(arrow);
            else
                Hide(arrow);
        };
        handlers.Add(relay, handler);
        relay.HoverChanged += handler;
    }

    private Arrow CreateArrow(Selectable selectable)
    {
        var label = selectable.GetComponentInChildren<TMP_Text>(true);
        var parent = label != null ? label.rectTransform : selectable.transform;
        var root = Instantiate(arrowPrefab, parent, false);
        root.name = "HoverArrow";
        root.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        foreach (var g in root.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;
        var group = root.GetComponent<CanvasGroup>();
        if (group == null)
            group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        var arrow = new Arrow
        {
            Root = root,
            Group = group,
            Label = label,
            BasePos = root.anchoredPosition
        };
        root.gameObject.SetActive(false);
        return arrow;
    }

    private void Place(Arrow a)
    {
        if (a.Label == null || string.IsNullOrEmpty(a.Label.text))
            return;
        a.Label.ForceMeshUpdate();
        var bounds = a.Label.textBounds;
        var pos = a.Root.localPosition;
        pos.x = arrowOnRight ? bounds.max.x + gap : bounds.min.x - gap;
        pos.y = bounds.center.y;
        a.Root.localPosition = pos;

        a.BasePos = a.Root.anchoredPosition;
    }

    private void Show(Arrow a)
    {
        Kill(a);
        a.Root.gameObject.SetActive(true);
        Place(a);
        a.Root.anchoredPosition = a.BasePos;
        a.Fade = a.Group.DOFade(1f, fadeTime).SetUpdate(true);
        a.Move = a.Root
            .DOAnchorPos(a.BasePos + shift, halfPeriod)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void Hide(Arrow a)
    {
        if (!a.Root.gameObject.activeSelf)
            return;
        Kill(a);
        a.Fade = a.Group.DOFade(0f, fadeTime)
            .SetUpdate(true)
            .OnComplete(() => a.Root.gameObject.SetActive(false));
    }

    private static void Kill(Arrow a)
    {
        a.Move?.Kill();
        a.Fade?.Kill();
    }

    private void OnDisable()
    {
        foreach (var a in arrows.Values)
        {
            Kill(a);
            a.Group.alpha = 0f;
            a.Root.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        foreach (var pair in handlers)
            if (pair.Key != null)
                pair.Key.HoverChanged -= pair.Value;
        foreach (var a in arrows.Values)
            Kill(a);
    }
}