/// <summary>
/// [KHUNG - CHƯA NỐI UI] Container mặc giáp: mỗi ô chỉ nhận một loại trang bị cố định.
/// Kế thừa <see cref="ItemContainer"/> và override <see cref="CanAccept"/> để lọc theo <see cref="ItemType"/>.
/// Nhờ dùng chung <see cref="IItemContainer"/>, khi cần chỉ việc dựng UI trỏ tới container này —
/// toàn bộ logic thao tác chuột (SlotInteraction) tự chạy đúng, không phải viết lại.
/// </summary>
public class EquipmentContainer : ItemContainer
{
    /// <summary>Loại trang bị hợp lệ cho từng ô, theo thứ tự chỉ số ô.</summary>
    public static readonly ItemType[] DefaultSlots =
    {
        ItemType.Helmet,
        ItemType.Chestplate,
        ItemType.Leggings,
        ItemType.Boots,
    };

    private readonly ItemType[] slotFilters;

    public EquipmentContainer(ItemType[] slotFilters = null)
        : base((slotFilters ?? DefaultSlots).Length)
    {
        this.slotFilters = slotFilters ?? DefaultSlots;
    }

    public override bool CanAccept(int index, ItemDefinition item)
    {
        if (item == null) return true; // cho phép lấy đồ ra (đặt null).
        if (index < 0 || index >= slotFilters.Length) return false;
        return item.Type == slotFilters[index];
    }
}
