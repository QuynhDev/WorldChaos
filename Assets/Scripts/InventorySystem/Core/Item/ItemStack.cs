using UnityEngine;

/// <summary>
/// Một "chồng" vật phẩm: gồm loại vật phẩm (<see cref="ItemDefinition"/>) và số lượng.
/// Quy ước xuyên suốt hệ thống: một slot rỗng được biểu diễn bằng <c>null</c>,
/// còn một <see cref="ItemStack"/> đã tồn tại thì luôn hợp lệ (Item != null, Count >= 1).
/// Là class thuần C# (không phải MonoBehaviour) để logic tồn kho tách khỏi UI và test được.
/// </summary>
public class ItemStack
{
    public ItemDefinition Item { get; }
    public int Count { get; set; }

    public ItemStack(ItemDefinition item, int count = 1)
    {
        Item = item;
        Count = Mathf.Max(1, count);
    }

    /// <summary>Số lượng tối đa mỗi chồng (lấy từ định nghĩa vật phẩm).</summary>
    public int MaxStackSize => Item != null ? Item.MaxStackSize : 0;

    public bool IsFull => Count >= MaxStackSize;

    /// <summary>Còn nhét thêm được bao nhiêu vào chồng này.</summary>
    public int SpaceLeft => Mathf.Max(0, MaxStackSize - Count);

    /// <summary>Hai chồng có thể gộp vào nhau không (cùng loại và loại đó cho phép stack).</summary>
    public bool CanStackWith(ItemStack other)
    {
        return other != null
            && other.Item == Item
            && MaxStackSize > 1;
    }

    /// <summary>Tạo bản sao độc lập (dùng khi tách nửa chồng, cầm vật phẩm lên chuột...).</summary>
    public ItemStack Clone() => new ItemStack(Item, Count);

    public override string ToString()
        => Item == null ? "Empty" : $"{Item.DisplayName} x{Count}";
}
