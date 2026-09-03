using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Cấu hình tồn kho người chơi: kích thước hotbar, số hàng/cột của tồn kho chính, và đồ khởi đầu.
/// Tạo asset qua menu: Create > Inventory System > Inventory Config.
/// </summary>
[CreateAssetMenu(menuName = "Inventory System/Inventory Config", fileName = "InventoryConfig")]
public class InventoryConfig : ScriptableObject
{
    [Header("Kích thước")]
    [field: SerializeField] [field: Min(1)] public int HotbarSize { get; private set; } = 9;
    [field: SerializeField] [field: Min(0)] public int MainRows { get; private set; } = 3;
    [field: SerializeField] [field: Min(1)] public int Columns { get; private set; } = 9;

    /// <summary>Tổng số ô của vùng tồn kho chính (không tính hotbar).</summary>
    public int MainSlotCount => MainRows * Columns;

    [Header("Đồ khởi đầu (để test nhanh)")]
    [field: SerializeField] public List<StartingItem> StartingItems { get; private set; } = new List<StartingItem>();

    [Serializable]
    public struct StartingItem
    {
        public ItemDefinition Item;
        [Min(1)] public int Count;
    }
}
