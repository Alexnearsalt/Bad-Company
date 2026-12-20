using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SwitchPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup[] groups = System.Array.Empty<CanvasGroup>();
    [SerializeField] private int initialIndex;

    public int CurrentIndex { get; private set; } = -1;
    public bool IsOpen => CurrentIndex >= 0;

    private void Awake() => OpenPanel(initialIndex);

    public void OpenPanel(int index)
    {
        if (index < -1 || index >= groups.Length || (index >= 0 && groups[index] == null))
        {
            Debug.LogError($"Нет группы с индексом {index}", this);
            return;
        }

        if (IsOpen && CurrentIndex != index && CurrentIndex < groups.Length && groups[CurrentIndex] != null)
            ClearSelection(groups[CurrentIndex]);

        CurrentIndex = index;
        for (var i = 0; i < groups.Length; i++)
        {
            var visible = i == index;
            var group = groups[i];
            if (group == null)
                continue;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }

    public void HideAll() => OpenPanel(-1);

    private static void ClearSelection(CanvasGroup group)
    {
        var events = EventSystem.current;
        var selected = events != null ? events.currentSelectedGameObject : null;
        if (selected == null || !selected.transform.IsChildOf(group.transform))
            return;

        // Выпадающий список создаёт свой Canvas и блокирует клики даже при скрытии родителя.
        selected.GetComponentInParent<TMP_Dropdown>()?.Hide();
        if (!events.alreadySelecting)
            events.SetSelectedGameObject(null);
    }
}
