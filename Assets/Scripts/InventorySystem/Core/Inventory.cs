using UnityEngine;

/// <summary>
/// Tồn kho người chơi: gộp HAI vùng trong cùng một container (giống Minecraft) —
/// vùng HOTBAR ở đầu mảng [0, HotbarSize) và vùng TỒN KHO CHÍNH ở sau [HotbarSize, SlotCount).
/// Gộp chung một mảng giúp thao tác "di chuyển nhanh" (shift-click) giữa hai vùng rất tự nhiên.
/// </summary>
public class Inventory : ItemContainer
{
    /// <summary>Số ô của hàng hotbar. Các ô này nằm ở đầu mảng: chỉ số 0..HotbarSize-1.</summary>
    public int HotbarSize { get; }

    /// <summary>Chỉ số ô đầu tiên của vùng tồn kho chính.</summary>
    public int MainStart => HotbarSize;

    public Inventory(int mainSlotCount, int hotbarSize)
        : base(hotbarSize + Mathf.Max(0, mainSlotCount))
    {
        HotbarSize = Mathf.Max(0, hotbarSize);
    }

    /// <summary>Ô <paramref name="index"/> có thuộc hàng hotbar không.</summary>
    public bool IsHotbar(int index) => index >= 0 && index < HotbarSize;

    /// <summary>
    /// Di chuyển nhanh (shift-click) toàn bộ chồng ở ô <paramref name="index"/> sang VÙNG CÒN LẠI:
    /// hotbar -> tồn kho chính, hoặc tồn kho chính -> hotbar. Phần không nhét được sẽ ở lại ô cũ.
    /// </summary>
    public void QuickMove(int index)
    {
        ItemStack stack = GetSlot(index);
        if (stack == null) return;

        int start, end;
        if (IsHotbar(index))
        {
            start = MainStart;
            end = SlotCount;
        }
        else
        {
            start = 0;
            end = HotbarSize;
        }

        int leftover = AddItemInRange(stack.Item, stack.Count, start, end);

        if (leftover <= 0)
            SetSlot(index, null);
        else if (leftover != stack.Count)
        {
            stack.Count = leftover;
            SetSlot(index, stack);
        }
        // leftover == stack.Count: không nhét được gì, giữ nguyên.
    }
}
