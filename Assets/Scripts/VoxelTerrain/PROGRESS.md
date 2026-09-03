# WorldChaos — Voxel Terraforming: Tài liệu bàn giao tiến độ

> Cập nhật: 2026-09-01. Dùng để tiếp tục ở scene/session khác. Đọc file này trước khi làm tiếp.

---

## 1. Ý tưởng game & tầm nhìn terrain

**WorldChaos: Chủ nhân của một Thế giới (địa linh).** Người chơi được cấp một "thế giới" ngẫu nhiên
để xây dựng, phát triển (kinh doanh, cướp đoạt thế giới khác, vượt độ kiếp, phòng thủ trước xâm lược).
Có thể tạo/đi tới các thế giới ngẫu nhiên khác qua cổng dịch chuyển.

**Terrain mong muốn** (đã chốt qua thảo luận):
- Giống map game **Muck (Dani)**: ngẫu nhiên, **hữu hạn**, dạng đảo.
- **Phá được VÀ đắp được** (terraform 2 chiều), cảm giác đào/đắp mượt kiểu **Astroneer**.
- Thế giới ban đầu **nhỏ**, người chơi **tự mở rộng diện tích đất** bằng cách đắp đất từ tài nguyên
  (sản xuất hoặc cướp được).
- Có **giới hạn thế giới**: ban đầu nhỏ-vừa; người chơi KHÔNG đắp/đi vượt ra ngoài giới hạn đó.
  Giới hạn này **nâng cấp được** bằng cách thu thập "tài nguyên không gian" (vd 150×150 → 300×300).

---

## 2. Quyết định kiến trúc đã chốt

| Vấn đề | Quyết định |
|---|---|
| Biểu diễn địa hình | **Density field 3D** (không phải heightmap 2D), để đào được hang/mái vòm |
| Trích xuất bề mặt | **Marching Cubes** (dễ học, cùng phong cách Sebastian Lague mà project đang theo) |
| Thế giới vô hạn? | **KHÔNG** — hữu hạn. Không cần streaming/octree/LOD-theo-view. |
| Có chia chunk? | **CÓ**, nhưng là "đơn vị cập nhật cục bộ" (để remesh nhanh khi đào), KHÔNG phải để load vô tận. Chunk lazy trong Dictionary. |
| Kích thước world | Cố định "kích thước TỐI ĐA" ngay từ đầu (hệ toạ độ chunk phủ sẵn). Dữ liệu chunk chỉ tạo khi cần. |
| Giới hạn gameplay | Là **một con số riêng** (nửa cạnh), tách khỏi kích thước dữ liệu. Nâng cấp = tăng số này. |
| Vùng mở rộng khi nâng cấp | **Không gian trống** (air) — người chơi tự đắp 100%. KHÔNG tự sinh địa hình cho vành đai mới. |
| Ranh giới cản người chơi | **Tường chắn vật lý** (collider) — không đi/đào/đắp ra ngoài được. |
| Reuse code cũ | `Noise.cs` + `FalloffGenerator.cs` giữ nguyên 100%, chỉ dùng để sinh đảo BAN ĐẦU. |

**Công thức density:** `density(x,y,z) = y - groundHeight(x,z) + edit`
- `density < 0` ⇒ **ĐẤT** (solid); `density > 0` ⇒ **KHÔNG KHÍ/nước**; mặt đất ở `density == 0`.
- Ngoài vùng đảo (groundHeight ≤ 0) ⇒ luôn air ⇒ world khởi đầu rỗng, chờ người chơi đắp.
- Quy ước "âm = đất" khớp trực tiếp bảng Marching Cubes chuẩn (Bourke) ⇒ normal tự hướng ra ngoài, không cần đảo winding.

**Chỉnh sửa lưu dạng sparse:** `Dictionary<Vector3Int, float> edits` — chỉ lưu delta những voxel người chơi đã đụng vào ⇒ nhẹ RAM, dễ save/load sau này.

---

## 3. Các file đã tạo (Assets/Scripts/VoxelTerrain/)

### Core/MarchingCubes.cs
- Static class. Bảng `EdgeTable[256]` + `TriTable[256][]` chuẩn Paul Bourke.
- `Polygonise(sampler, origin, size, verts, tris)`: sinh mesh cho một khối density.
- **Có dedup vertex theo cạnh** (chia sẻ vertex trong 1 chunk) ⇒ normal mượt trong nội bộ chunk.
- Đã kiểm chứng winding: normal đỉnh cầu +Y, đáy −Y, ~93% tam giác hướng ra ngoài.

### Core/VoxelWorld.cs  (trái tim hệ thống — MonoBehaviour)
- Sinh đảo ban đầu bằng `Noise` + `FalloffGenerator` (islandSize, ở giữa world).
- `SampleDensity(x,y,z)`, `GroundHeight(x,z)`.
- **API terraform:** `Dig(worldPos, radius, strength)` (đào) / `Build(...)` (đắp) / `ModifyDensity(...)`.
  - Brush hình cầu **có trọng số theo khoảng cách** (mượt), clamp density (`densityClamp`) để không trôi vô hạn.
- Quản lý chunk lazy: tự tạo chunk khi đắp vào vùng trống, tự huỷ chunk khi đào rỗng hoàn toàn.
- `GenerateWorld()` (gọi trong Awake, hoặc context-menu "Regenerate World").
- Tham số Inspector: worldSizeVoxels, chunkSize, VoxelScale, islandSize, seed, noiseScale, octaves,
  persistance, lacunarity, noiseOffset, useFalloff, heightMultiplier, baseHeight, densityClamp, terrainMaterial.

### Core/VoxelChunk.cs  (MonoBehaviour — MeshFilter/Renderer/Collider)
- KHÔNG tự lưu density; đọc từ world theo vùng của mình ⇒ không lỗi trùng dữ liệu ở biên chunk.
- `Rebuild(updateCollider)` → gọi Marching Cubes. `RefreshCollider()` tách riêng (bake collider đắt).
- Mesh dùng IndexFormat.UInt32 (an toàn cho chunk lớn).

### WorldBoundary.cs  (MonoBehaviour)
- 4 collider tường bao quanh giới hạn hình vuông. `showWalls` để hiện/ẩn tường.
- `SetLimit(halfExtent)` / `Expand(delta)` → nâng cấp mở rộng. **KHÔNG đụng dữ liệu terrain.**
- `Contains(worldPos)` → dùng để chặn terraform ngoài biên.

### TerraformBrush.cs  (MonoBehaviour)
- Raycast từ camera. **Chuột trái = ĐÀO, chuột phải = ĐẮP, lăn chuột = đổi bán kính.**
- Dùng New Input System (`Mouse.current`) khớp InputManager sẵn có.
- Chặn terraform khi hit point ngoài `boundary.Contains(...)`.
- Tham số: radius, strength, maxDistance, terrainMask, aimFromScreenCenter, scrollToResize, min/maxRadius.

### VoxelTerrain.mat
- Material URP Lit màu xanh, gán cho terrainMaterial của VoxelWorld.

---

## 4. Setup đã cài trong scene WorldGen (Assets/Scenes/WorldGen.unity)

- **VoxelWorld**: pos (−48, 0, −48) để tâm đảo về gốc (0,0,0). Layer **3 (Environment)**.
  world 96×48×96, island 48, seed 12345, heightMultiplier 16, baseHeight 6, material VoxelTerrain.
- **WorldBoundary**: nối world, limitHalfExtent 24 (vùng 48×48 khớp đảo), tường vô hình.
- **TerraformBrush**: nối world + Main Camera + boundary, radius 3, strength 3.
- **Player Capsule**: dời lên (0, 30, 0) để rơi xuống đảo.
- Terrain heightmap **cũ đã TẮT**: `Map Generator`, `Mesh`, `Texture` (SetActive false).

**Cách test:** bấm Play → player rơi xuống đứng trên đảo → giữ chuột trái đào / phải đắp / lăn chuột đổi cỡ.

**Kiểm chứng đã chạy (Play thật):** 19 chunk (~7800 tris), 0 lỗi/cảnh báo, player dừng ở y≈15.67
(khớp groundHeight ~15.5 ⇒ đứng vững trên terrain voxel), Dig/Build runtime remesh đúng, Build tạo chunk mới ở vùng trống (19→20).

---

## 5. GOTCHAS / lưu ý quan trọng

- **Layer 3 = "Environment"** là layer mà `PlayerConfig.GroundLayers` (value=8 = bit 3) dùng để CheckSphere ground.
  ⇒ Mọi terrain người chơi đứng lên PHẢI ở layer 3. Chunk kế thừa layer của GameObject VoxelWorld ⇒ đặt VoxelWorld layer 3.
  (Đây chính là bug ban đầu: scene WorldGen mesh cũ ở layer 0 nên player không bao giờ "grounded" → input di chuyển như không chạy.)
- World đặt lệch (−48,−48) là để tâm đảo trùng gốc toạ độ; nếu đổi worldSize nhớ chỉnh lại offset & vị trí player.
- `Awake` mới sinh world ⇒ ở Edit mode scene chỉ có GameObject rỗng; phải Play mới thấy terrain.
- `execute_code` (Unity MCP) chạy compiler **codedom (C# 6)**: tránh `Object` mập mờ (dùng `UnityEngine.Object`), tránh pattern bị chặn (File.Delete, AssetDatabase.DeleteAsset… cần safety_checks=false).

---

## 6. CHƯA làm — danh sách việc còn lại (ưu tiên gợi ý)

1. **Nối tài nguyên vào Build/nâng cấp** (gameplay cốt lõi):
   - `Build()` trừ vật liệu trước khi cho đắp.
   - "Tài nguyên không gian" → gọi `WorldBoundary.Expand()` để mở giới hạn.
2. **Save/Load world**: serialize `VoxelWorld.edits` (Dictionary) + seed + limit hiện tại. Đủ để tái tạo y hệt.
3. **Làm mượt normal xuyên biên chunk**: hiện normal chia sẻ chỉ trong 1 chunk ⇒ seam hơi gợn giữa các chunk.
   Cách: sample thêm 1 lớp voxel biên khi RecalculateNormals, hoặc tính normal từ gradient density.
4. **Texturing địa hình**: triplanar theo độ cao/normal, hoặc vertex color theo `TerrainType` regions (tái dùng khái niệm cũ). Mesh voxel không có UV lưới đều.
5. **Tối ưu hiệu năng**: đẩy Marching Cubes sang Job System/Burst hoặc compute shader khi world lớn; throttle collider bake khi kéo brush (đã có sẵn cờ `updateCollider`).
6. **Nhiều thế giới / cổng dịch chuyển**: mỗi world = một VoxelWorld độc lập (seed riêng). Load/unload khi qua cổng.
7. **Mặt dưới đảo (floating island)**: hiện đáy phẳng ở y=0. Muốn đảo lơ lửng thì carve underside bằng noise thứ 2.
8. **Hiệu ứng ranh giới**: tường năng lượng/sương mù gắn theo `limitHalfExtent` (hiện tường vô hình).
9. **Feedback đào/đắp**: particle, âm thanh, đổi màu vùng vừa terraform.

---

## 7. Bước tiếp theo đề xuất

Ưu tiên (2) Save/Load và (1) nối tài nguyên — vì đó là vòng lặp gameplay cốt lõi "đắp đất mở rộng thế giới".
Song song có thể làm (3) mượt normal + (4) texturing để terrain đẹp hơn khi demo.
