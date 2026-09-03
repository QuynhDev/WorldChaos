using System;

/// <summary>
/// Giao diện chung cho MỌI thứ chứa vật phẩm: tồn kho chính, hotbar, ô giáp, bàn chế tạo, rương...
/// Nhờ giao diện này mà logic thao tác chuột (<see cref="SlotInteraction"/>) và UI slot
/// (<c>InventorySlotUI</c>) dùng lại được cho mọi loại container mà không cần biết cụ thể là loại nào.
/// Đây chính là "khung" để sau này cắm thêm giáp / chế tạo mà không sửa code cũ.
/// </summary>
public interface IItemContainer
{
    /// <summary>Tổng số ô của container.</summary>
    int SlotCount { get; }

    /// <summary>Lấy chồng vật phẩm ở ô <paramref name="index"/>, hoặc <c>null</c> nếu ô rỗng.</summary>
    ItemStack GetSlot(int index);

    /// <summary>Đặt (hoặc xoá bằng <c>null</c>) chồng vật phẩm ở ô <paramref name="index"/>. Phải bắn <see cref="SlotChanged"/>.</summary>
    void SetSlot(int index, ItemStack stack);

    /// <summary>
    /// Ô <paramref name="index"/> có nhận được vật phẩm loại này không.
    /// Mặc định luôn true; ô chuyên biệt (giáp, kết quả chế tạo...) override để lọc.
    /// </summary>
    bool CanAccept(int index, ItemDefinition item);

    /// <summary>Bắn khi một ô đổi nội dung. Tham số là chỉ số ô; -1 nghĩa là "toàn bộ đã đổi".</summary>
    event Action<int> SlotChanged;
}
