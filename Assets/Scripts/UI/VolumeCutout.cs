using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public sealed class VolumeCutout : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text label;
    [SerializeField] private Shader shader;

    private const int MaxGlyphs = 4;
    private readonly Vector4[] glyphRects = new Vector4[MaxGlyphs];
    private readonly Vector4[] glyphUVs = new Vector4[MaxGlyphs];
    private RawImage surface;
    private Image fill;
    private Material cutout;

    private void Awake()
    {
        surface = GetComponent<RawImage>();
        fill = slider.fillRect.GetComponent<Image>();
        cutout = new Material(shader);
        surface.material = cutout;
        surface.color = fill.color;
        surface.texture = label.fontSharedMaterial.mainTexture;
    }

    private void OnEnable()
    {
        if (!shader.isSupported)
            return;

        surface.enabled = true;
        ShowCutout(false);
        label.OnPreRenderText += UpdateGlyphs;
        label.havePropertiesChanged = true;
        label.SetVerticesDirty();
    }

    private void OnDisable()
    {
        label.OnPreRenderText -= UpdateGlyphs;
        ShowCutout(false);
        surface.enabled = false;
    }

    private void OnDestroy() => Destroy(cutout);

    private void UpdateGlyphs(TMP_TextInfo info)
    {
        var rectTransform = surface.rectTransform;
        var area = rectTransform.rect;
        if (info.characterCount < 1 || info.characterCount > MaxGlyphs ||
            area.width <= 0f || area.height <= 0f)
        {
            ShowCutout(false);
            return;
        }

        var toArea = rectTransform.worldToLocalMatrix * label.rectTransform.localToWorldMatrix;
        for (int i = 0; i < info.characterCount; i++)
        {
            ref var glyph = ref info.characterInfo[i];
            if (!glyph.isVisible || glyph.materialReferenceIndex != 0)
            {
                ShowCutout(false);
                return;
            }

            var min = toArea.MultiplyPoint3x4(glyph.vertex_BL.position);
            var max = toArea.MultiplyPoint3x4(glyph.vertex_TR.position);
            glyphRects[i] = new Vector4(
                (min.x - area.xMin) / area.width, (min.y - area.yMin) / area.height,
                (max.x - area.xMin) / area.width, (max.y - area.yMin) / area.height);
            var uvMin = glyph.vertex_BL.uv;
            var uvMax = glyph.vertex_TR.uv;
            glyphUVs[i] = new Vector4(uvMin.x, uvMin.y, uvMax.x, uvMax.y);
        }

        cutout.SetVectorArray("_GlyphRects", glyphRects);
        cutout.SetVectorArray("_GlyphUVs", glyphUVs);
        cutout.SetFloat("_GlyphCount", info.characterCount);
        cutout.SetFloat("_Progress", slider.normalizedValue);
        ShowCutout(true);
    }

    private void ShowCutout(bool visible)
    {
        surface.canvasRenderer.SetAlpha(visible ? 1f : 0f);
        fill.canvasRenderer.SetAlpha(visible ? 0f : 1f);
        label.canvasRenderer.SetAlpha(visible ? 0f : 1f);
    }
}
