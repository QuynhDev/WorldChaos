using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Bộ điều phối giao diện tồn kho: sinh các ô UI từ prefab, đồng bộ chúng với model
/// <see cref="Inventory"/>, và định tuyến thao tác chuột (trái / phải / shift-di chuyển nhanh)
/// tới <see cref="SlotInteraction"/>. Quản lý mở/đóng cửa sổ tồn kho, đổi bản đồ input, và
/// hình vật phẩm dưới con trỏ.
///
/// HÀNG HOTBAR luôn hiển thị; CỬA SỔ TỒN KHO CHÍNH bật/tắt bằng phím (mặc định E).
/// Các slot dùng chung một prefab: ô hotbar map tới chỉ số [0, HotbarSize), ô chính map tới phần còn lại.
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [Header("Nguồn dữ liệu")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Prefab & nơi chứa ô")]
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private RectTransform hotbarParent;   // GridLayoutGroup, luôn hiện
    [SerializeField] private RectTransform mainParent;     // GridLayoutGroup, nằm trong mainPanel

    [Header("Cửa sổ & con trỏ")]
    [SerializeField] private GameObject mainPanel;         // cửa sổ tồn kho chính (bật/tắt)
    [SerializeField] private CursorItemUI cursor;          // hình đồ đang cầm theo chuột

    [Header("Phím & con trỏ chuột")]
    [SerializeField] private Key toggleKey = Key.E;
    [SerializeField] private bool lockCursorWhenClosed = true;

    public bool IsOpen { get; private set; }

    private Inventory Inventory => playerInventory != null ? playerInventory.Inventory : null;
    private readonly SlotInteraction interaction = new SlotInteraction();
    private InventorySlotUI[] slotViews;

    private void Start()
    {
        if (playerInventory == null || Inventory == null)
        {
            Debug.LogError("[InventoryUI] Chưa gán PlayerInventory hoặc Inventory chưa khởi tạo.");
            enabled = false;
            return;
        }

        BuildSlots();

        Inventory.SlotChanged += OnSlotChanged;
        interaction.HeldChanged += OnHeldChanged;
        playerInventory.OnSelectedHotbarChanged += OnSelectedHotbarChanged;

        OnHeldChanged();
        RefreshHotbarHighlight();
        SetOpen(false); // bắt đầu đóng, chỉ hiện hotbar.
    }

    private void OnDestroy()
    {
        if (Inventory != null) Inventory.SlotChanged -= OnSlotChanged;
        interaction.HeldChanged -= OnHeldChanged;
        if (playerInventory != null) playerInventory.OnSelectedHotbarChanged -= OnSelectedHotbarChanged;
    }

    private void BuildSlots()
    {
        slotViews = new InventorySlotUI[Inventory.SlotCount];

        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            RectTransform parent = Inventory.IsHotbar(i) ? hotbarParent : mainParent;
            if (parent == null) continue;

            InventorySlotUI view = Instantiate(slotPrefab, parent);
            view.name = $"Slot_{i}";
            view.Bind(Inventory, i, HandleSlotClick);
            slotViews[i] = view;
        }
    }

    // ---- Đồng bộ model -> view ----

    private void OnSlotChanged(int index)
    {
        if (index < 0) // -1: vẽ lại tất cả
        {
            if (slotViews != null)
                foreach (var v in slotViews) v?.Refresh();
            return;
        }
        if (slotViews != null && index < slotViews.Length)
            slotViews[index]?.Refresh();
    }

    private void OnHeldChanged()
    {
        if (cursor != null) cursor.Set(interaction.Held);
    }

    private void OnSelectedHotbarChanged(int _) => RefreshHotbarHighlight();

    private void RefreshHotbarHighlight()
    {
        if (slotViews == null) return;
        for (int i = 0; i < Inventory.HotbarSize && i < slotViews.Length; i++)
            slotViews[i]?.SetHighlight(i == playerInventory.SelectedHotbarIndex);
    }

    // ---- Thao tác chuột trên một ô ----

    private void HandleSlotClick(InventorySlotUI slot, PointerEventData eventData)
    {
        if (!IsOpen) return; // chỉ tương tác khi cửa sổ mở.

        bool shift = IsShiftHeld();

        if (shift)
        {
            // Di chuyển nhanh giữa hotbar <-> tồn kho chính.
            if (slot.Container is Inventory inv) inv.QuickMove(slot.Index);
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // Nhấp đúp: gom mọi chồng cùng loại vào chồng đang cầm (lần nhấp đầu đã nhặt chồng này lên).
            if (eventData.clickCount >= 2)
                interaction.CollectMatching(slot.Container);
            else
                interaction.LeftClick(slot.Container, slot.Index);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
            interaction.RightClick(slot.Container, slot.Index);
    }

    private static bool IsShiftHeld()
    {
        Keyboard kb = Keyboard.current;
        return kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
    }

    // ---- Mở / đóng cửa sổ ----

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb[toggleKey].wasPressedThisFrame) SetOpen(!IsOpen);
            else if (IsOpen && kb.escapeKey.wasPressedThisFrame) SetOpen(false);
        }

        if (IsOpen && cursor != null && Mouse.current != null)
            cursor.FollowCursor(Mouse.current.position.ReadValue());
    }

    public void SetOpen(bool open)
    {
        IsOpen = open;
        if (mainPanel != null) mainPanel.SetActive(open);

        if (!open)
        {
            // Đóng cửa sổ: trả đồ đang cầm về kho để không mất.
            interaction.ReturnHeldTo(Inventory);
        }

        // Con trỏ chuột + bản đồ input.
        Cursor.lockState = open ? CursorLockMode.None
                                : (lockCursorWhenClosed ? CursorLockMode.Locked : CursorLockMode.None);
        Cursor.visible = open;

        if (InputManager.Instance != null)
        {
            if (open) InputManager.Instance.SwitchToUIMap();
            else InputManager.Instance.SwitchToGameplayMap();
        }
    }
}
