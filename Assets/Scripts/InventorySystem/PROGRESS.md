# WorldChaos — Inventory System: Tài liệu bàn giao tiến độ

> Cập nhật: 2026-09-01. Dùng để tiếp tục ở scene/session khác. Đọc file này trước khi làm tiếp.

---

## 1. Mục tiêu & phạm vi (đã chốt)

Xây hệ thống tồn kho kiểu **Minecraft**, tổ chức code giống `CharacterSystem` / `ProceduralGeneration`
(tách `Core` / `Configs` / `Components`, không dùng namespace, config bằng `ScriptableObject` với
`[field: SerializeField]`, New Input System).

**Làm trong đợt này:**
- **Thanh chứa đồ (tồn kho chính)** + **hotbar** — đầy đủ tính năng.
- **Stacking**: gộp chồng cùng loại tới giới hạn `MaxStackSize`.
- **Thao tác chuột nhanh kiểu Minecraft**: trái nhặt/đặt cả chồng, phải nhặt nửa/đặt 1, tráo đổi khác loại,
  **shift = di chuyển nhanh** giữa hotbar ↔ tồn kho chính.
- **Chọn hotbar**: phím số 1-9 + lăn chuột.
- **Mở/đóng cửa sổ** tồn kho (phím E), đổi bản đồ input, con trỏ chuột theo hình đồ đang cầm.

**Chỉ dựng KHUNG (chưa nối UI), để cập nhật sau:**
- **Mặc giáp** — `EquipmentContainer` (ô lọc theo loại: mũ/giáp/quần/giày).
- **Chế tạo** — `CraftingContainer` (lưới nguyên liệu + ô kết quả, chỗ móc công thức).

---

## 2. Quyết định kiến trúc

| Vấn đề | Quyết định |
|---|---|
| Ô rỗng biểu diễn thế nào | Bằng `null`. Một `ItemStack` đã tồn tại thì luôn hợp lệ (Item != null, Count ≥ 1). |
| Hotbar và tồn kho chính | **Gộp CHUNG một container** (giống Minecraft): hotbar = ô `[0, HotbarSize)`, chính = phần còn lại. Nhờ vậy shift-move giữa hai vùng rất tự nhiên. |
| Tách model / view | Model (`Inventory`, `SlotInteraction`) là **C# thuần**, không phụ thuộc UI ⇒ test được, tái dùng được. `PlayerInventory` = điểm vào gameplay; `InventoryUI` = hiển thị. |
| Logic thao tác chuột | Gom vào **`SlotInteraction`** (giữ "chồng đang cầm" = cursor stack), làm việc qua interface `IItemContainer` ⇒ dùng lại cho MỌI container (kho, giáp, chế tạo, rương...). |
| Khung mở rộng | **`IItemContainer`** + `CanAccept(index, item)` là chốt chặn. Ô chuyên biệt chỉ cần override `CanAccept` là hệ thao tác chuột tự chạy đúng, **không sửa code cũ**. |
| UI sinh động | `InventoryUI` **tự sinh ô từ 1 prefab** vào 2 GridLayoutGroup (hotbar + lưới chính) theo config ⇒ đổi số ô chỉ cần sửa config. |
| Text số lượng | **TextMeshPro** (TMP Essentials đã có trong project). |
| Input | Phím/nút đọc trực tiếp `Keyboard.current` / `Mouse.current` (khớp cách `TerraformBrush` đang làm). Click ô qua `IPointerClickHandler` (uGUI EventSystem). |

**Bảng quy tắc thao tác chuột (Minecraft, đã cài trong `SlotInteraction`):**

| Tình huống | Chuột TRÁI | Chuột PHẢI |
|---|---|---|
| Tay trống, ô có đồ | Nhặt **cả chồng** | Nhặt **nửa chồng** (làm tròn lên) |
| Đang cầm, ô rỗng | Đặt **hết** xuống | Đặt **1** cái |
| Đang cầm, ô cùng loại | **Gộp** tối đa vào ô | Nhả **1** cái (nếu chưa đầy) |
| Đang cầm, ô khác loại | **Tráo đổi** | **Tráo đổi** |
| **Nhấp đúp** trái vào 1 món | **Gom** mọi chồng cùng loại trong kho vào chồng đang cầm tới khi đầy | — |
| Shift + click (bất kỳ) | **Di chuyển nhanh** hotbar ↔ kho chính | — |

> Gom (nhấp đúp): lần nhấp đầu nhặt chồng lên tay, lần thứ hai gom. Hút từ chồng **chưa đầy trước**, rồi mới tới chồng đầy (`SlotInteraction.CollectMatching`). Bỏ qua đồ không stack được (max = 1).

---

## 3. Các file đã tạo (Assets/Scripts/InventorySystem/)

### Core/ — logic thuần C# (không đụng UI)
- **Item/ItemType.cs** — enum phân loại (Generic/Block/Material/Tool/Weapon/Consumable + Helmet/Chestplate/Leggings/Boots chừa cho giáp). Thêm loại mới ở cuối để không phá giá trị đã lưu.
- **Item/ItemStack.cs** — chồng vật phẩm (Item + Count). `CanStackWith`, `SpaceLeft`, `IsFull`, `Clone`.
- **Containers/IItemContainer.cs** — interface chung: `SlotCount`, `GetSlot/SetSlot`, `CanAccept`, sự kiện `SlotChanged`.
- **Containers/ItemContainer.cs** — container mảng cơ bản + **thuật toán stacking** (`AddItem`, `AddItemInRange`): lấp chồng cùng loại trước, rồi mới đổ vào ô rỗng.
- **Inventory.cs** — kho người chơi = hotbar + chính trong 1 mảng; `IsHotbar`, **`QuickMove(index)`** (shift-move sang vùng còn lại).
- **SlotInteraction.cs** — TRÁI TIM thao tác chuột: giữ `Held` (chồng ở con trỏ), `LeftClick`/`RightClick`, `ReturnHeldTo` (trả đồ khi đóng kho).
- **Containers/EquipmentContainer.cs** — *[KHUNG]* ô giáp lọc theo `ItemType` (override `CanAccept`).
- **Containers/CraftingContainer.cs** — *[KHUNG]* lưới nguyên liệu + ô kết quả, hàm `EvaluateRecipe()` để trống.

### Configs/ — ScriptableObject
- **ItemDefinition.cs** — định nghĩa 1 loại vật phẩm: Id, DisplayName, Description, Icon(Sprite), MaxStackSize, Type, WorldPrefab (chừa nối VoxelTerrain/thả đồ). Menu: `Create > Inventory System > Item Definition`.
- **InventoryConfig.cs** — HotbarSize, MainRows, Columns, danh sách `StartingItems` (đồ khởi đầu để test). Menu: `Create > Inventory System > Inventory Config`.

### Components/ — MonoBehaviour
- **PlayerInventory.cs** — sở hữu model `Inventory`, nạp đồ khởi đầu, chọn hotbar (phím số + lăn chuột), `AddItem(...)`, `SelectedItem`. **Điểm vào phía gameplay.**
- **UI/InventorySlotUI.cs** — view 1 ô: icon + số lượng + khung sáng; `IPointerClickHandler` đẩy click lên `InventoryUI`.
- **UI/CursorItemUI.cs** — hình đồ "dính" con trỏ khi đang cầm.
- **UI/InventoryUI.cs** — điều phối: **tự sinh 36 ô** từ prefab, đồng bộ model↔view qua `SlotChanged`, định tuyến trái/phải/shift, mở/đóng cửa sổ (phím E), khoá/mở con trỏ, đổi input map.

### Samples/ — dữ liệu + UI mẫu (tự sinh, để test ngay)
- **Item_dirt / stone / apple / sword .asset** — 4 vật phẩm mẫu (icon là ô màu tự sinh). dirt/stone stack 64, apple 16, sword 1.
- **PlayerInventoryConfig.asset** — hotbar 9, kho chính 3×9=27. Đồ khởi đầu: **dirt ×100** (test tràn stack → 64+36), stone ×64, apple ×5, sword ×1.
- **InventorySlot.prefab** — prefab 1 ô (nền + Icon + Count(TMP) + Highlight) mà `InventoryUI` nhân bản.

---

## 4. Setup đã cài trong scene RIÊNG: Inventory (Assets/Scenes/Inventory.unity)

> Toàn bộ inventory nằm ở **scene riêng `Inventory.unity`** (đã tách khỏi WorldGen). Scene này chạy độc lập được.

Các root trong scene: **Main Camera**, **EventSystem**, **InventoryCanvas**, **InventorySystem**.
- **InventoryCanvas** (ScreenSpaceOverlay, CanvasScaler 1920×1080, GraphicRaycaster), sortingOrder 100.
  - **Hotbar** — GridLayoutGroup 9 cột, neo đáy-giữa, luôn hiện.
  - **MainPanel** — nền tối, chứa **MainGrid** (9 cột × 3 hàng). **Bật/tắt bằng E** (khởi đầu ẩn).
  - **Cursor** — hình đồ đang cầm (raycast off, vẽ trên cùng).
- **EventSystem** + `InputSystemUIInputModule` (`AssignDefaultActions()`).
- **InventorySystem** (GameObject) — gắn `PlayerInventory` (Config = PlayerInventoryConfig) + `InventoryUI` (đã nối đủ 6 tham chiếu: playerInventory, slotPrefab, hotbarParent, mainParent, mainPanel, cursor).
- **Main Camera** — nền xám để Game view không trống (Canvas overlay không cần camera để vẽ, nhưng để cho đầy đủ).

**KHÔNG có Input Manager trong scene này** — inventory chạy độc lập không cần nó (`InventoryUI` đã null-guard `InputManager.Instance` và tự quản con trỏ; click qua EventSystem, phím qua `Keyboard.current`). Cố tình bỏ để: (a) khỏi NRE khi domain-reload lúc recompile, (b) tránh trùng singleton khi load additive.

**Muốn dùng chung với WorldGen:** load `Inventory.unity` **additive** cùng scene gameplay — khi đó `InputManager` của scene gameplay sẽ là singleton, và `InventoryUI` tự tìm thấy để đổi input map khi mở/đóng kho.

**Cách test:** mở `Assets/Scenes/Inventory.unity` → bấm Play → hotbar hiện ở đáy với dirt/stone/apple/sword. Nhấn **E** mở kho.
Trái/phải chuột để cầm/đặt/tách chồng, **shift-click** để dồn nhanh, **1-9 / lăn chuột** đổi ô hotbar.

**Kiểm chứng đã chạy:**
- **Self-test logic** (execute_code, không cần UI): stacking khi thêm (100→64+36), maxStack 1 chiếm 2 ô,
  trái nhặt-cả-chồng / gộp-tới-đầy / đặt-hết, phải nhặt-nửa (7→4/3) / đặt-1, tráo đổi khác loại,
  QuickMove hotbar→chính, EquipmentContainer từ chối sai loại — **tất cả PASS**.
- **Play mode thật**: 0 lỗi; model nạp đúng 5 ô khởi đầu (Slot0=Đất×64, Slot1=Đất×36);
  sinh đúng **9 ô hotbar + 27 ô chính = 36**; `SetOpen(true/false)` bật/tắt MainPanel + khoá/mở con trỏ đúng.

---

## 5. GOTCHAS / lưu ý quan trọng

- **Quy ước `null` = ô rỗng** xuyên suốt. `SetSlot` tự chuẩn hoá chồng Count≤0 về `null`. Đừng tạo `ItemStack` Count=0.
- **`Inventory` là C# thuần, tạo ở `PlayerInventory.Awake`** (không phải field Unity) ⇒ Unity không serialize mảng ô ⇒ `null` trong mảng an toàn (nếu sau này `[SerializeField]` mảng `ItemStack`, Unity sẽ thay `null` bằng object rỗng — phải đổi cách xử lý).
- **Chỉ số hotbar = `[0, HotbarSize)`**; UI hotbar và UI kho chính là 2 GridLayoutGroup khác nhau nhưng cùng trỏ về 1 `Inventory`. `InventoryUI.slotViews[i]` map 1-1 với chỉ số ô.
- **Click chỉ xử lý khi cửa sổ mở** (`IsOpen`) — tránh lỡ tay nhặt đồ lúc đang chơi. Muốn hotbar click cả khi đóng thì sửa `HandleSlotClick`.
- **Lăn chuột đang bị TerraformBrush dùng để đổi bán kính** (scene WorldGen). Hiện cả hai cùng nghe scroll ⇒ có thể xung đột. Tạm thời tắt `useScrollWheel` ở `PlayerInventory` hoặc `scrollToResize` ở `TerraformBrush` tuỳ ngữ cảnh. (Xem mục 6.)
- **`GameObject.Find` KHÔNG thấy object inactive** ⇒ khi kho đóng, tìm MainPanel bằng Find sẽ ra null (bình thường). Dùng tham chiếu trực tiếp.
- **`execute_code` (Unity MCP)**: Roslyn không có ⇒ chạy **codedom (C# 6)**. KHÔNG viết `using`/`namespace` (code là thân method); tránh pattern-matching `is T x` (C# 7); dùng `UnityEngine.Object` cho rõ ràng; đặt asset qua `SerializedObject` + backing field `"<Prop>k__BackingField"` cho property private-set.
- **Đóng kho khi đang cầm đồ** → `ReturnHeldTo` dồn đồ về kho (không thả rơi ra thế giới). Nếu muốn thả rơi thì móc vào đây sau.

---

## 6. CHƯA làm — danh sách việc còn lại (ưu tiên gợi ý)

1. **Nối NHẶT ĐỒ với thế giới**: khi đào block ở VoxelTerrain → `PlayerInventory.AddItem(itemCủaBlock, 1)`.
   Khi đặt/đắp → trừ `SelectedItem`. Đây là vòng lặp gameplay cốt lõi, gắn thẳng với hệ đắp đất mở rộng world.
2. **Giải quyết xung đột lăn chuột** hotbar vs TerraformBrush: ví dụ chỉ cho brush đổi bán kính khi giữ 1 phím (Alt), còn scroll thường = đổi hotbar.
3. **Kéo-thả (drag) chia đồ**: giữ trái kéo qua nhiều ô để rải đều; giữ phải kéo để rải mỗi ô 1 cái (Minecraft "paint drag"). Hiện mới có click.
4. **Tooltip** khi rê chuột lên ô (tên + mô tả). `InventorySlotUI` đã sẵn chỗ móc `IPointerEnter` để thêm.
5. **Nối UI cho KHUNG có sẵn**: dựng panel cho `EquipmentContainer` (4 ô giáp) và `CraftingContainer` (2×2 + kết quả) — chỉ cần sinh `InventorySlotUI` trỏ tới container tương ứng, `SlotInteraction` tự chạy. Viết `CraftingRecipe` (ScriptableObject) + `EvaluateRecipe()`.
6. **Thả đồ ra thế giới**: click ra ngoài ô / phím Q → spawn `ItemDefinition.WorldPrefab`. Thay `ReturnHeldTo` khi đóng kho nếu muốn.
7. **Save/Load kho**: serialize danh sách (itemId, count, slotIndex). `ItemDefinition.Id` đã có sẵn để map.
8. **Hiển thị vật phẩm đang cầm trên tay nhân vật** (3D) theo `SelectedItem` — nối với `CharacterSystem`.
9. **Âm thanh / hiệu ứng** khi nhặt, đặt, chọn hotbar.

---

## 7. Bước tiếp theo đề xuất

Ưu tiên (1) nối nhặt/đặt đồ với VoxelTerrain — để inventory có ý nghĩa gameplay ngay (đào ra đất → vào kho → đắp mở rộng world).
Song song xử lý (2) xung đột scroll cho đỡ khó chịu khi test. Kéo-thả (3) và tooltip (4) làm sau để trải nghiệm mượt hơn.
Khi cần chế tạo/giáp thì mở lại mục 5 — khung đã sẵn, chủ yếu là dựng UI + công thức.
