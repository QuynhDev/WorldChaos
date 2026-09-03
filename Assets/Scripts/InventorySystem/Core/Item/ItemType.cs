/// <summary>
/// Phân loại vật phẩm. Dùng để lọc slot chuyên biệt (giáp, nguyên liệu chế tạo...)
/// ở các container tương lai qua <see cref="IItemContainer.CanAccept"/>.
/// Thêm loại mới ở cuối để không phá vỡ giá trị enum đã lưu.
/// </summary>
public enum ItemType
{
    Generic = 0,
    Block = 1,
    Material = 2,
    Tool = 3,
    Weapon = 4,
    Consumable = 5,

    // --- Khung cho hệ thống mặc giáp (chưa dùng, chừa sẵn) ---
    Helmet = 100,
    Chestplate = 101,
    Leggings = 102,
    Boots = 103,
}
