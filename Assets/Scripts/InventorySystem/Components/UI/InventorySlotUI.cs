using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// View của MỘT ô: hiện icon + số lượng, tô sáng khi được chọn, và báo click chuột lên trên.
/// Được <c>InventoryUI</c> sinh ra hàng loạt từ prefab và gắn vào một cặp (container, index).
/// Không tự xử lý logic tồn kho — chỉ đẩy sự kiện click cho <c>InventoryUI</c> quyết định.
/// </summary>
public class InventorySlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject highlight; // khung sáng khi ô hotbar được chọn (tuỳ chọn)

    public IItemContainer Container { get; private set; }
    public int Index { get; private set; }

    private Action<InventorySlotUI, PointerEventData> onClick;

    /// <summary>Nối ô UI này với một ô dữ liệu cụ thể và callback xử lý click.</summary>
    public void Bind(IItemContainer container, int index, Action<InventorySlotUI, PointerEventData> clickHandler)
    {
        Container = container;
        Index = index;
        onClick = clickHandler;
        SetHighlight(false);
        Refresh();
    }

    /// <summary>Vẽ lại theo nội dung ô hiện tại.</summary>
    public void Refresh()
    {
        ItemStack stack = Container?.GetSlot(Index);

        if (stack == null || stack.Item == null)
        {
            if (icon != null) { icon.enabled = false; icon.sprite = null; }
            if (countText != null) countText.text = string.Empty;
            return;
        }

        if (icon != null)
        {
            icon.enabled = true;
            icon.sprite = stack.Item.Icon;
        }
        if (countText != null)
            countText.text = stack.Count > 1 ? stack.Count.ToString() : string.Empty;
    }

    public void SetHighlight(bool on)
    {
        if (highlight != null) highlight.SetActive(on);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick?.Invoke(this, eventData);
    }
}
