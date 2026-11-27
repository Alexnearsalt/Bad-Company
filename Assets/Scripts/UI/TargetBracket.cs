using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class TargetBracket : MonoBehaviour
{
    [SerializeField] private RectTransform frame;
    [SerializeField] private CinemachineCamera vcam;
    [SerializeField] private float padding = 8f;
    [SerializeField] private Vector2 minSize = new Vector2(24f, 40f);
    [SerializeField] private bool clampToScreen = true;
    [SerializeField] private float smooth = 25f;
    [SerializeField] private Color color = new Color32(235, 240, 245, 220);
    [SerializeField] private float thickness = 2f;
    [SerializeField] private float armRatio = 0.4f;
    [SerializeField] private float armMin = 30f;
    [SerializeField] private float armMax = 220f;
    [SerializeField, Range(0.1f, 0.5f)] private float maxArmFraction = 0.45f;
    private readonly RectTransform[] lines = new RectTransform[8];

    private readonly List<Renderer> targets = new();
    private Canvas rootCanvas;
    private bool hasTarget;
    private bool snap;
    private Vector2 curPos, curSize;

    private void Awake()
    {
        rootCanvas = frame.GetComponentInParent<Canvas>().rootCanvas;
        var img = frame.GetComponent<Image>();
        if (img != null) 
            img.enabled = false;
        BuildLines();
        frame.gameObject.SetActive(false);
    }

    private void BuildLines()
    {
        for (int i = 0; i < 4; i++)
        {
            var a = new Vector2(i & 1, i >> 1);
            lines[i * 2] = CreateLine("H" + i, a);
            lines[i * 2 + 1] = CreateLine("V" + i, a);
        }
    }

    private RectTransform CreateLine(string n, Vector2 anchor)
    {
        var go = new GameObject(n, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(frame, false);
        rt.SetAsFirstSibling();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = Vector2.zero;
        var im = go.GetComponent<Image>();
        im.color = color;
        im.raycastTarget = false;
        return rt;
    }

    private void UpdateLines(Vector2 sizePx, float scale)
    {
        var armX = Mathf.Round(Mathf.Min(Mathf.Clamp(sizePx.x * armRatio, armMin, armMax), sizePx.x * maxArmFraction));
        var armY = Mathf.Round(Mathf.Min(Mathf.Clamp(sizePx.y * armRatio, armMin, armMax), sizePx.y * maxArmFraction));
        var th = Mathf.Max(1f, Mathf.Round(thickness));
        for (int i = 0; i < 4; i++)
        {
            lines[i * 2].sizeDelta = new Vector2(armX / scale, th / scale);
            lines[i * 2 + 1].sizeDelta = new Vector2(th / scale, armY / scale);
        }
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
        if (!hasTarget) 
            frame.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!hasTarget) 
            return;
        if (vcam == null) 
            vcam = transform.root.GetComponentInChildren<CinemachineCamera>(true);
        if (vcam == null) 
        {
            frame.gameObject.SetActive(false); 
            return; 
        }
        var lens = vcam.Lens;
        var aspect = (float)Screen.width / Screen.height;
        var view = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * vcam.transform.worldToLocalMatrix;
        var proj = Matrix4x4.Perspective(lens.FieldOfView, aspect, lens.NearClipPlane, lens.FarClipPlane);
        var vp = proj * view;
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
                var w = t.TransformPoint(corner);
                var clip = vp * new Vector4(w.x, w.y, w.z, 1f);
                if (clip.w <= 0f)
                {
                    frame.gameObject.SetActive(false);
                    return;
                }
                var sp = new Vector2(
                    (clip.x / clip.w * 0.5f + 0.5f) * Screen.width,
                    (clip.y / clip.w * 0.5f + 0.5f) * Screen.height);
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
        UpdateLines(s, scale);
        if (!frame.gameObject.activeSelf)
            frame.gameObject.SetActive(true);
    }
}