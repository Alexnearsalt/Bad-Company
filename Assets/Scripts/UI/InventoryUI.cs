using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    private const float IconScale = 1.08f;

    [SerializeField] private PickUpObjects inventory;
    [SerializeField] private Image[] slots;
    [SerializeField] private Image[] slotFrames;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private RectTransform bar;
    [SerializeField] private RectTransform prompt;
    [SerializeField] private RectTransform microphone;
    [SerializeField] private Image micImage;
    [SerializeField] private Sprite idle;
    [SerializeField] private Sprite talking;

    private Material frameMaterial;
    private Material iconMaterial;

    private void Awake()
    {
        frameMaterial = new Material(slotFrames[0].material);
        frameMaterial.EnableKeyword("HUD_SLOT_FRAME");
        iconMaterial = new Material(slots[0].material);
        iconMaterial.EnableKeyword("HUD_SLOT_ICON");

        foreach (var frame in slotFrames)
            frame.material = frameMaterial;
        foreach (var icon in slots)
            icon.material = iconMaterial;
    }

    private void OnDestroy()
    {
        Destroy(frameMaterial);
        Destroy(iconMaterial);
    }

    private void OnEnable()
    {
        inventory.InventoryChanged += Refresh;
        Refresh();
        OnRectTransformDimensionsChange();
    }

    private void OnDisable()
    {
        inventory.InventoryChanged -= Refresh;
    }

    private void OnRectTransformDimensionsChange()
    {
        if (!bar)
            return;

        var size = ((RectTransform)transform).rect.size;
        bar.anchoredPosition = new Vector2(size.x * 0.5f - 123, 162 - size.y);
        microphone.anchoredPosition = new Vector2(size.x - 159, 159 - size.y);
        prompt.anchoredPosition = new Vector2(size.x * 0.5f - 80, 4 - size.y * 0.5f);
    }

    public void SetTalking(bool active) => micImage.sprite = active ? talking : idle;

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slotFrames[i].sprite = i == inventory.SelectedSlot ? selectedSprite : defaultSprite;
            var item = inventory.GetItem(i);
            var icon = slots[i];
            icon.sprite = item ? item.Icon : null;
            icon.enabled = icon.sprite != null;
            if (!icon.enabled)
                continue;

            var frame = slotFrames[i].rectTransform;
            var size = icon.sprite.rect.size * IconScale;
            icon.rectTransform.sizeDelta = size;
            icon.rectTransform.anchoredPosition = frame.anchoredPosition + frame.rect.center
                - icon.rectTransform.rect.center;
        }
    }
}
