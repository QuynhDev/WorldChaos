using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Thành phần gắn lên người chơi: sở hữu model <see cref="Inventory"/> (dữ liệu thuần C#),
/// quản lý ô hotbar đang chọn, và nhận input chọn hotbar (phím số 1-9 + lăn chuột).
/// Đây là điểm vào phía gameplay (tương tự Player.cs): nơi khác gọi <see cref="AddItem"/> để nhặt đồ,
/// đọc <see cref="SelectedItem"/> để biết người chơi đang cầm gì.
/// Phần hiển thị nằm ở InventoryUI, tách bạch model / view.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [field: SerializeField] public InventoryConfig Config { get; private set; }

    [Header("Chọn hotbar")]
    [SerializeField] private bool useNumberKeys = true;
    [SerializeField] private bool useScrollWheel = true;

    /// <summary>Model tồn kho (hotbar + tồn kho chính). Tạo ở Awake.</summary>
    public Inventory Inventory { get; private set; }

    /// <summary>Chỉ số ô hotbar đang chọn (0..HotbarSize-1).</summary>
    public int SelectedHotbarIndex { get; private set; }

    /// <summary>Vật phẩm ở ô hotbar đang chọn (có thể null).</summary>
    public ItemStack SelectedItem => Inventory?.GetSlot(SelectedHotbarIndex);

    public event Action<int> OnSelectedHotbarChanged;

    private void Awake()
    {
        if (Config == null)
        {
            Debug.LogError("[PlayerInventory] Chưa gán InventoryConfig!");
            Config = ScriptableObject.CreateInstance<InventoryConfig>();
        }

        Inventory = new Inventory(Config.MainSlotCount, Config.HotbarSize);
        AddStartingItems();
    }

    private void AddStartingItems()
    {
        if (Config.StartingItems == null) return;
        foreach (var entry in Config.StartingItems)
        {
            if (entry.Item == null) continue;
            Inventory.AddItem(entry.Item, Mathf.Max(1, entry.Count));
        }
    }

    private void Update()
    {
        if (Inventory == null) return; // an toàn khi hot-reload script lúc đang Play.
        if (useNumberKeys) HandleNumberKeys();
        if (useScrollWheel) HandleScroll();
    }

    private void HandleNumberKeys()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // digit1Key..digit9Key nằm liền nhau trong enum Key -> duyệt theo offset.
        for (int i = 0; i < Inventory.HotbarSize && i < 9; i++)
        {
            var key = (Key)((int)Key.Digit1 + i);
            if (kb[key].wasPressedThisFrame)
            {
                SelectHotbar(i);
                break;
            }
        }
    }

    private void HandleScroll()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        float scroll = mouse.scroll.ReadValue().y;
        if (Mathf.Approximately(scroll, 0f)) return;

        // Lăn lên -> lùi ô (giống Minecraft), lăn xuống -> tiến ô.
        int dir = scroll > 0f ? -1 : 1;
        int size = Inventory.HotbarSize;
        SelectHotbar(((SelectedHotbarIndex + dir) % size + size) % size);
    }

    /// <summary>Chọn ô hotbar; bỏ qua nếu ngoài phạm vi hoặc không đổi.</summary>
    public void SelectHotbar(int index)
    {
        if (index < 0 || index >= Inventory.HotbarSize) return;
        if (index == SelectedHotbarIndex) return;

        SelectedHotbarIndex = index;
        OnSelectedHotbarChanged?.Invoke(index);
    }

    /// <summary>Nhặt/thêm đồ vào tồn kho. Trả về số lượng còn thừa (0 = nhét hết).</summary>
    public int AddItem(ItemDefinition item, int amount) => Inventory.AddItem(item, amount);
}
