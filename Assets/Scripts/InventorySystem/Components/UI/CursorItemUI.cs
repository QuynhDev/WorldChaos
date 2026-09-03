using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hình vật phẩm "dính" ở con trỏ chuột khi đang cầm một chồng (cursor stack).
/// InventoryUI gọi <see cref="Set"/> mỗi khi chồng đang cầm đổi, và cập nhật vị trí theo chuột mỗi frame.
/// Icon nên đặt raycastTarget = false để không chặn click xuống các ô bên dưới.
/// </summary>
public class CursorItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;

    private RectTransform rect;

    private void Awake()
    {
        rect = (RectTransform)transform;
        Set(null);
    }

    /// <summary>Đặt nội dung hiển thị; null = ẩn.</summary>
    public void Set(ItemStack stack)
    {
        bool has = stack != null && stack.Item != null;
        gameObject.SetActive(has);
        if (!has) return;

        if (icon != null)
        {
            icon.enabled = true;
            icon.sprite = stack.Item.Icon;
        }
        if (countText != null)
            countText.text = stack.Count > 1 ? stack.Count.ToString() : string.Empty;
    }

    /// <summary>Dời hình theo vị trí con trỏ (screenPosition tính bằng pixel màn hình).</summary>
    public void FollowCursor(Vector2 screenPosition)
    {
        if (rect != null) rect.position = screenPosition;
    }
}
