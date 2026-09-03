using UnityEngine;

/// <summary>
/// Định nghĩa một loại vật phẩm (dạng dữ liệu, tạo được nhiều asset). Không giữ số lượng —
/// số lượng nằm ở <see cref="ItemStack"/>. Tạo asset qua menu: Create > Inventory System > Item Definition.
/// </summary>
[CreateAssetMenu(menuName = "Inventory System/Item Definition", fileName = "NewItem")]
public class ItemDefinition : ScriptableObject
{
    [field: SerializeField] public string Id { get; private set; } = "item_id";
    [field: SerializeField] public string DisplayName { get; private set; } = "New Item";
    [field: SerializeField] [field: TextArea] public string Description { get; private set; }

    [field: SerializeField] public Sprite Icon { get; private set; }

    [field: SerializeField] [field: Min(1)] public int MaxStackSize { get; private set; } = 64;

    [field: SerializeField] public ItemType Type { get; private set; } = ItemType.Generic;

    /// <summary>
    /// (Tuỳ chọn) prefab dùng khi thả vật phẩm ra thế giới hoặc khi đặt block.
    /// Chừa sẵn để nối với VoxelTerrain / hệ thống rơi đồ sau này.
    /// </summary>
    [field: SerializeField] public GameObject WorldPrefab { get; private set; }
}
