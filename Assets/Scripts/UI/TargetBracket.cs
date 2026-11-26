using System.Collections.Generic;
using UnityEngine;

public class TargetBracket : MonoBehaviour
{
    [SerializeField] private RectTransform frame;
    [SerializeField] private Camera cam;
    [SerializeField] private float padding = 8f;
    [SerializeField] private Vector2 minSize = new Vector2(24f, 40f);
    [SerializeField] private bool clampToScreen = true;
    [SerializeField] private float smooth = 25f;

    private readonly List<Renderer> targets = new();
    private Canvas rootCanvas;
    private bool hasTarget;
    private bool snap;
    private Vector2 curPos, curSize;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        rootCanvas = frame.GetComponentInParent<Canvas>().rootCanvas;
        frame.gameObject.SetActive(false);
    }

    public void SetTarget(GameObject go)
    {
        targets.Clear();
        if (go != null)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
                if (r is MeshRenderer || r is SkinnedMeshRenderer)
                    targets.Add(r);
        }
        hasTarget = targets.Count > 0;
        snap = true;
        if (!hasTarget) frame.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!hasTarget) return;
        var min = new Vector2(float.MaxValue, float.MaxValue);
        var max = new Vector2(float.MinValue, float.MinValue);
        foreach (var r in targets)
        {
            if (r == null) 
            { 
                SetTarget(null); 
                return; 
            }
            var b = r.localBounds;
            var t = r.transform;
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents, new Vector3(
                    (i & 1) == 0 ? -1 : 1,
                    (i & 2) == 0 ? -1 : 1,
                    (i & 4) == 0 ? -1 : 1));
                var sp = cam.WorldToScreenPoint(t.TransformPoint(corner));
                if (sp.z <= 0f) 
                { 
                    frame.gameObject.SetActive(false); 
                    return; 
                }
                min = Vector2.Min(min, sp);
                max = Vector2.Max(max, sp);
            }
        }
        if (clampToScreen)
        {
            min = Vector2.Max(min, Vector2.zero);
            max = Vector2.Min(max, new Vector2(Screen.width, Screen.height));
        }
        min -= Vector2.one * padding;
        max += Vector2.one * padding;
        var size = Vector2.Max(max - min, minSize);
        var center = (min + max) * 0.5f;
        var pos = center - size * 0.5f;
        if (snap || smooth <= 0f)
        {
            curPos = pos; 
            curSize = size; 
            snap = false;
        }
        else
        {
            var k = 1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime);
            curPos = Vector2.Lerp(curPos, pos, k);
            curSize = Vector2.Lerp(curSize, size, k);
        }
        var p = new Vector2(Mathf.Round(curPos.x), Mathf.Round(curPos.y));
        var s = new Vector2(Mathf.Round(curSize.x), Mathf.Round(curSize.y));
        var scale = rootCanvas.scaleFactor;
        frame.anchoredPosition = p / scale;
        frame.sizeDelta = s / scale;
        if (!frame.gameObject.activeSelf) 
            frame.gameObject.SetActive(true);
    }
}