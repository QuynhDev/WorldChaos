using System;
using UnityEngine;

/// <summary>
/// Container vật phẩm cơ bản: một mảng ô, có sự kiện đổi ô và thuật toán gộp chồng (stacking)
/// khi nhặt/thêm vật phẩm — giống Minecraft (ưu tiên lấp vào chồng cùng loại còn trống trước,
/// rồi mới đến ô rỗng). Các container chuyên biệt (giáp, chế tạo) kế thừa và override
/// <see cref="CanAccept"/> để lọc loại vật phẩm.
/// </summary>
public class ItemContainer : IItemContainer
{
    private readonly ItemStack[] slots;

    public int SlotCount => slots.Length;

    public event Action<int> SlotChanged;

    public ItemContainer(int size)
    {
        slots = new ItemStack[Mathf.Max(0, size)];
    }

    public ItemStack GetSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return null;
        return slots[index];
    }

    public void SetSlot(int index, ItemStack stack)
    {
        if (index < 0 || index >= slots.Length) return;

        // Chuẩn hoá: chồng rỗng/hết số lượng -> null, để "null == ô rỗng" luôn đúng.
        slots[index] = (stack != null && stack.Count > 0) ? stack : null;
        SlotChanged?.Invoke(index);
    }

    public virtual bool CanAccept(int index, ItemDefinition item) => true;

    /// <summary>Bắn sự kiện "toàn bộ đổi" — dùng khi vừa nạp lại nhiều ô một lúc.</summary>
    protected void RaiseChangedAll() => SlotChanged?.Invoke(-1);

    /// <summary>
    /// Thêm vật phẩm vào toàn bộ container (dùng khi nhặt đồ). Trả về số lượng CÒN THỪA
    /// không nhét được (0 nghĩa là nhét hết).
    /// </summary>
    public int AddItem(ItemDefinition item, int amount)
        => AddItemInRange(item, amount, 0, slots.Length);

    /// <summary>Như <see cref="AddItem(ItemDefinition,int)"/> nhưng nhận cả một <see cref="ItemStack"/>.</summary>
    public int AddItem(ItemStack stack)
    {
        if (stack == null) return 0;
        return AddItem(stack.Item, stack.Count);
    }

    /// <summary>
    /// Thêm vật phẩm nhưng chỉ trong khoảng ô [start, end). Dùng cho "di chuyển nhanh" (shift-click)
    /// giữa vùng hotbar và vùng tồn kho chính. Trả về số lượng còn thừa.
    /// </summary>
    public int AddItemInRange(ItemDefinition item, int amount, int start, int end)
    {
        if (item == null || amount <= 0) return 0;

        start = Mathf.Clamp(start, 0, slots.Length);
        end = Mathf.Clamp(end, 0, slots.Length);

        // Bước 1: lấp vào các chồng cùng loại còn chỗ.
        for (int i = start; i < end && amount > 0; i++)
        {
            ItemStack s = slots[i];
            if (s == null || s.Item != item || s.IsFull) continue;
            if (!CanAccept(i, item)) continue;

            int moved = Mathf.Min(s.SpaceLeft, amount);
            s.Count += moved;
            amount -= moved;
            SlotChanged?.Invoke(i);
        }

        // Bước 2: đổ phần còn lại vào các ô rỗng.
        for (int i = start; i < end && amount > 0; i++)
        {
            if (slots[i] != null) continue;
            if (!CanAccept(i, item)) continue;

            int moved = Mathf.Min(item.MaxStackSize, amount);
            slots[i] = new ItemStack(item, moved);
            amount -= moved;
            SlotChanged?.Invoke(i);
        }

        return amount;
    }
}
