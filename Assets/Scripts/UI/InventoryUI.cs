using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PickUpObjects inventory;
    [SerializeField] private Image[] slots;
    [SerializeField] private RectTransform selection;
    [SerializeField] private RectTransform bar;
    [SerializeField] private RectTransform prompt;
    [SerializeField] private RectTransform microphone;
    [SerializeField] private Image micImage;
    [SerializeField] private Sprite idle;
    [SerializeField] private Sprite talking;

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
        selection.anchoredPosition = new Vector2(inventory.SelectedSlot * 138, 0);
        for (int i = 0; i < slots.Length; i++)
        {
            var item = inventory.GetItem(i);
            slots[i].sprite = item ? item.Icon : null;
            slots[i].enabled = slots[i].sprite != null;
        }
    }
}
