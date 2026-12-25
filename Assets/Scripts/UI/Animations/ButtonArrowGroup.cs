using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonArrowGroup : MonoBehaviour
{
    [SerializeField] private RectTransform arrowPrefab;
    [Tooltip("Horizontal travel towards the label. Gap is the starting distance.")]
    [SerializeField] private Vector2 shift = new Vector2(14f, 0f);
    [SerializeField] private float gap = 12f;
    [SerializeField] private bool arrowOnRight;
    [SerializeField] private float halfPeriod = 0.45f;
    [SerializeField] private float fadeTime = 0.12f;
    [SerializeField] private bool reactToSelection;

    private sealed class Arrow
    {
        public RectTransform Root;
        public Image Icon;
        public Color IdleColor;
        public CanvasGroup Group;
        public TMP_Text Label;
        public Action<bool> HoverHandler;
        public Action<TMP_TextInfo> TextHandler;
        public Vector3 BasePos;
        public Vector3 Offset;
        public bool Hovered;
        public Tween Move;
        public Tween Fade;
    }

    private readonly Dictionary<HoverArrow, Arrow> arrows = new();

    private void Awake()
    {
        if (arrowPrefab == null)
        {
            Debug.LogError("ButtonArrowGroup requires an arrow prefab.", this);
            return;
        }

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
        var arrow = new Arrow();
        if (selectable.transform.Find("HoverArrow") is RectTransform icon && icon.TryGetComponent(out Image image))
        {
            arrow.Root = icon;
            arrow.Icon = image;
            arrow.IdleColor = image.color;
            arrow.BasePos = icon.anchoredPosition;
        }
        arrows.Add(relay, arrow);
        arrow.HoverHandler = hovered =>
        {
            if (hovered && isActiveAndEnabled && selectable.IsInteractable())
            {
                if (arrow.Root == null)
                    CreateArrow(selectable, arrow);
                Show(arrow);
            }
            else if (arrow.Hovered)
                Hide(arrow);
        };
        relay.HoverChanged += arrow.HoverHandler;
    }

    private void CreateArrow(Selectable selectable, Arrow arrow)
    {
        var label = selectable.GetComponentInChildren<TMP_Text>(true);
        var parent = label != null ? label.rectTransform : selectable.transform;
        var root = Instantiate(arrowPrefab, parent, false);
        root.name = "HoverArrow";
        root.pivot = new Vector2(1f, 0.5f);
        if (!root.TryGetComponent<LayoutElement>(out var layout))
            layout = root.gameObject.AddComponent<LayoutElement>();
        layout.ignoreLayout = true;
        foreach (var g in root.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = false;
        var group = root.GetComponent<CanvasGroup>();
        if (group == null)
            group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        arrow.Root = root;
        arrow.Group = group;
        arrow.Label = label;
        if (label != null)
        {
            arrow.TextHandler = _ =>
            {
                if (arrow.Hovered)
                    Place(arrow, label.textBounds);
            };
            label.OnPreRenderText += arrow.TextHandler;
        }
    }

    private void Place(Arrow a, Bounds bounds)
    {
        if (bounds.size.x <= 0f || bounds.size.y <= 0f)
            return;

        var distance = Mathf.Max(0f, gap);
        var x = arrowOnRight ? bounds.max.x + distance : bounds.min.x - distance;
        a.BasePos = new Vector3(x, bounds.center.y, 0f);
        a.Root.localPosition = a.BasePos + a.Offset;
        if (a.Move != null)
            return;

        var travel = Mathf.Min(Mathf.Abs(shift.x), distance);
        var delta = new Vector3(arrowOnRight ? -travel : travel, shift.y, 0f);
        a.Fade = a.Group.DOFade(1f, fadeTime).SetUpdate(true);
        a.Move = DOVirtual.Float(0f, 1f, halfPeriod, progress =>
            {
                a.Offset = delta * progress;
                a.Root.localPosition = a.BasePos + a.Offset;
            })
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void Show(Arrow a)
    {
        Kill(a);
        a.Hovered = true;
        if (a.Icon != null)
        {
            a.Root.anchoredPosition = a.BasePos;
            a.Fade = a.Icon.DOFade(1f, fadeTime).SetUpdate(true);
            a.Move = a.Root.DOAnchorPosX(a.BasePos.x + Mathf.Min(shift.x, gap), halfPeriod)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            return;
        }
        a.Offset = Vector3.zero;
        var scale = a.Root.localScale;
        scale.x = arrowOnRight ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        a.Root.localScale = scale;
        a.Root.gameObject.SetActive(true);
        if (a.Label == null)
        {
            Rect rect = ((RectTransform)a.Root.parent).rect;
            Place(a, new Bounds(rect.center, rect.size));
        }
        else if (!a.Label.havePropertiesChanged && !string.IsNullOrEmpty(a.Label.text))
            Place(a, a.Label.textBounds);
        else
            a.Group.alpha = 0f;
    }

    private void Hide(Arrow a)
    {
        a.Hovered = false;
        Kill(a);
        if (a.Icon != null)
        {
            a.Fade = a.Icon.DOFade(a.IdleColor.a, fadeTime).SetUpdate(true);
            a.Move = a.Root.DOAnchorPosX(a.BasePos.x, fadeTime).SetUpdate(true);
            return;
        }
        a.Fade = a.Group.DOFade(0f, fadeTime)
            .SetUpdate(true)
            .OnComplete(() => a.Root.gameObject.SetActive(false));
    }

    private static void Kill(Arrow a)
    {
        a.Move?.Kill();
        a.Fade?.Kill();
        a.Move = null;
        a.Fade = null;
    }

    private void OnDisable()
    {
        foreach (var a in arrows.Values)
        {
            a.Hovered = false;
            Kill(a);
            if (a.Root == null)
                continue;
            if (a.Icon != null)
            {
                a.Root.anchoredPosition = a.BasePos;
                a.Icon.color = a.IdleColor;
                continue;
            }
            a.Group.alpha = 0f;
            a.Root.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        foreach (var pair in arrows)
        {
            if (pair.Key != null)
                pair.Key.HoverChanged -= pair.Value.HoverHandler;
            if (pair.Value.Label != null)
                pair.Value.Label.OnPreRenderText -= pair.Value.TextHandler;
            Kill(pair.Value);
        }
    }
}
