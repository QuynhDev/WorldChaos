/// <summary>
/// [KHUNG - CHƯA NỐI UI] Container chế tạo: một lưới ô nguyên liệu (Width x Height) và một ô kết quả.
/// Hiện chỉ dựng sẵn cấu trúc + chỗ móc công thức (recipe) để cập nhật sau.
/// Ô kết quả (chỉ số cuối) không cho đặt đồ trực tiếp vào — chỉ hệ thống công thức mới ghi.
/// </summary>
public class CraftingContainer : ItemContainer
{
    public int Width { get; }
    public int Height { get; }

    /// <summary>Chỉ số ô chứa kết quả chế tạo (ô cuối cùng).</summary>
    public int ResultIndex => Width * Height;

    public CraftingContainer(int width = 2, int height = 2)
        : base(width * height + 1) // + 1 ô kết quả
    {
        Width = width;
        Height = height;
    }

    public override bool CanAccept(int index, ItemDefinition item)
    {
        // Ô kết quả chỉ do hệ thống công thức điền, người chơi không đặt đồ vào.
        if (index == ResultIndex) return item == null;
        return true;
    }

    /// <summary>
    /// TODO (cập nhật sau): dò công thức từ lưới nguyên liệu và ghi ra ô kết quả.
    /// Sẽ nối vào một danh sách <c>CraftingRecipe</c> (ScriptableObject) khi làm hệ thống chế tạo.
    /// </summary>
    public void EvaluateRecipe()
    {
        // Chưa triển khai — chừa khung.
    }
}
