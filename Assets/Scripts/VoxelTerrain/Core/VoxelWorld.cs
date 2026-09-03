using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Thế giới voxel hữu hạn kiểu Muck: sinh một đảo ngẫu nhiên nhỏ ban đầu
/// (tái sử dụng Noise + FalloffGenerator hiện có), phần còn lại là không gian trống
/// để người chơi tự đắp đất bằng tài nguyên.
///
/// Density field: density = y - groundHeight(x,z) + edit
///   density &lt; 0 =&gt; đất, density &gt; 0 =&gt; không khí.
/// Chunk lazy: chỉ tạo/giữ chunk nào thực sự có bề mặt.
/// </summary>
public class VoxelWorld : MonoBehaviour
{
    [Header("Kích thước (đơn vị: voxel)")]
    [Tooltip("Kích thước TỐI ĐA world có thể lớn tới. Cố định, không đổi lúc runtime.")]
    public Vector3Int worldSizeVoxels = new Vector3Int(96, 48, 96);
    [Tooltip("Số cell mỗi trục của một chunk.")]
    public int chunkSize = 16;
    [Tooltip("1 voxel = bao nhiêu world unit.")]
    public float VoxelScale = 1f;

    [Header("Đảo khởi đầu (Noise + Falloff)")]
    [Tooltip("Bề rộng vùng đảo ban đầu (voxel), đặt ở giữa world.")]
    public int islandSize = 48;
    public int seed = 0;
    public float noiseScale = 25f;
    public int octaves = 4;
    [Range(0, 1)] public float persistance = 0.5f;
    public float lacunarity = 2f;
    public Vector2 noiseOffset = Vector2.zero;
    public bool useFalloff = true;
    [Tooltip("Độ cao địa hình tối đa của đảo (voxel).")]
    public float heightMultiplier = 16f;
    [Tooltip("Độ dày nền tối thiểu của đảo (voxel).")]
    public float baseHeight = 6f;

    [Header("Terraform")]
    [Tooltip("Giới hạn density sau khi chỉnh sửa, để tránh giá trị vô hạn.")]
    public float densityClamp = 4f;

    [Header("Rendering")]
    public Material terrainMaterial;

    // --- Runtime state ---
    private float[,] islandHeight;      // ground height (voxel) trên vùng đảo
    private int islandOriginX, islandOriginZ;
    private readonly Dictionary<Vector3Int, float> edits = new Dictionary<Vector3Int, float>();
    private readonly Dictionary<Vector3Int, VoxelChunk> chunks = new Dictionary<Vector3Int, VoxelChunk>();

    private Vector3Int chunkCount;

    private void Awake()
    {
        GenerateWorld();
    }

    [ContextMenu("Regenerate World")]
    public void GenerateWorld()
    {
        ClearWorld();

        chunkCount = new Vector3Int(
            Mathf.CeilToInt((float)worldSizeVoxels.x / chunkSize),
            Mathf.CeilToInt((float)worldSizeVoxels.y / chunkSize),
            Mathf.CeilToInt((float)worldSizeVoxels.z / chunkSize));

        BuildIslandHeightmap();

        // Chỉ dựng những chunk nằm trong phạm vi đảo (XZ) + toàn bộ Y.
        // Chunk trống sẽ tự bị loại trong CreateAndBuildChunk.
        int csx = Mathf.FloorToInt((float)islandOriginX / chunkSize);
        int cex = Mathf.CeilToInt((float)(islandOriginX + islandSize) / chunkSize);
        int csz = Mathf.FloorToInt((float)islandOriginZ / chunkSize);
        int cez = Mathf.CeilToInt((float)(islandOriginZ + islandSize) / chunkSize);

        for (int cx = csx; cx < cex; cx++)
        for (int cz = csz; cz < cez; cz++)
        for (int cy = 0; cy < chunkCount.y; cy++)
        {
            CreateAndBuildChunk(new Vector3Int(cx, cy, cz), true);
        }
    }

    private void BuildIslandHeightmap()
    {
        islandOriginX = (worldSizeVoxels.x - islandSize) / 2;
        islandOriginZ = (worldSizeVoxels.z - islandSize) / 2;

        float[,] noise = Noise.GenerateNoiseMap(
            islandSize, islandSize, seed, noiseScale, octaves, persistance, lacunarity, noiseOffset);

        float[,] falloff = useFalloff ? FalloffGenerator.GenerateFalloffMap(islandSize) : null;

        islandHeight = new float[islandSize, islandSize];
        for (int y = 0; y < islandSize; y++)
        for (int x = 0; x < islandSize; x++)
        {
            float h = noise[x, y];
            if (falloff != null) h = Mathf.Clamp01(h - falloff[x, y]);
            // h == 0 (rìa/biển) -> ground = 0 -> hoàn toàn air (không có đảo ở đó).
            islandHeight[x, y] = h <= 0.001f ? 0f : baseHeight + h * heightMultiplier;
        }
    }

    /// <summary>Độ cao mặt đất tại (x,z) world-voxel. 0 nghĩa là không có đất (air).</summary>
    public float GroundHeight(int x, int z)
    {
        int lx = x - islandOriginX;
        int lz = z - islandOriginZ;
        if (lx < 0 || lz < 0 || lx >= islandSize || lz >= islandSize) return 0f;
        return islandHeight[lx, lz];
    }

    /// <summary>Density tại một điểm góc voxel. &lt;0 = đất, &gt;0 = không khí.</summary>
    public float SampleDensity(int x, int y, int z)
    {
        float ground = GroundHeight(x, z);
        // Ngoài đảo (ground==0) coi như air ở mọi độ cao > 0; y==0 vẫn air để world khởi đầu rỗng.
        float baseDensity = (ground <= 0f) ? 1f : (y - ground);

        if (edits.TryGetValue(new Vector3Int(x, y, z), out float d))
            baseDensity += d;

        return baseDensity;
    }

    // =========================================================================
    //  TERRAFORM API
    // =========================================================================

    /// <summary>Đào đất (bỏ solid) tại vị trí world-space.</summary>
    public void Dig(Vector3 worldPos, float radius, float strength, bool updateCollider = true)
        => ModifyDensity(worldPos, radius, +Mathf.Abs(strength), updateCollider);

    /// <summary>Đắp đất (thêm solid) tại vị trí world-space.</summary>
    public void Build(Vector3 worldPos, float radius, float strength, bool updateCollider = true)
        => ModifyDensity(worldPos, radius, -Mathf.Abs(strength), updateCollider);

    /// <summary>
    /// signedAmount &gt; 0: đẩy density lên (đào). &lt; 0: đẩy xuống (đắp).
    /// Brush hình cầu có trọng số theo khoảng cách -&gt; bề mặt mượt.
    /// </summary>
    public void ModifyDensity(Vector3 worldPos, float radius, float signedAmount, bool updateCollider = true)
    {
        // world -> voxel space
        Vector3 local = transform.InverseTransformPoint(worldPos) / VoxelScale;
        int r = Mathf.CeilToInt(radius / VoxelScale);
        Vector3Int center = Vector3Int.RoundToInt(local);

        Vector3Int min = new Vector3Int(int.MaxValue, int.MaxValue, int.MaxValue);
        Vector3Int max = new Vector3Int(int.MinValue, int.MinValue, int.MinValue);
        bool any = false;

        float voxelRadius = radius / VoxelScale;

        for (int dz = -r; dz <= r; dz++)
        for (int dy = -r; dy <= r; dy++)
        for (int dx = -r; dx <= r; dx++)
        {
            Vector3Int p = new Vector3Int(center.x + dx, center.y + dy, center.z + dz);
            if (p.x < 0 || p.y < 0 || p.z < 0 ||
                p.x > worldSizeVoxels.x || p.y > worldSizeVoxels.y || p.z > worldSizeVoxels.z)
                continue;

            float dist = Vector3.Distance(local, p);
            if (dist > voxelRadius) continue;

            float falloff = 1f - (dist / voxelRadius);       // 1 ở tâm, 0 ở rìa
            float change = signedAmount * falloff;
            if (Mathf.Abs(change) < 1e-5f) continue;

            edits.TryGetValue(p, out float cur);
            float newEdit = cur + change;

            // Clamp density tổng để không trôi vô hạn.
            float baseD = SampleDensity(p.x, p.y, p.z) - cur; // density gốc (không edit)
            float total = Mathf.Clamp(baseD + newEdit, -densityClamp, densityClamp);
            newEdit = total - baseD;

            edits[p] = newEdit;

            if (p.x < min.x) min.x = p.x; if (p.y < min.y) min.y = p.y; if (p.z < min.z) min.z = p.z;
            if (p.x > max.x) max.x = p.x; if (p.y > max.y) max.y = p.y; if (p.z > max.z) max.z = p.z;
            any = true;
        }

        if (!any) return;
        RebuildRegion(min, max, updateCollider);
    }

    private void RebuildRegion(Vector3Int min, Vector3Int max, bool updateCollider)
    {
        // Một điểm P là góc của chunk C nếu C*cs <= P <= C*cs+cs.
        // Do đó quét dải chunk phủ [min,max], nới thêm 1 để chắc chắn khâu biên.
        int cxMin = Mathf.FloorToInt((float)(min.x - 1) / chunkSize);
        int cyMin = Mathf.FloorToInt((float)(min.y - 1) / chunkSize);
        int czMin = Mathf.FloorToInt((float)(min.z - 1) / chunkSize);
        int cxMax = Mathf.FloorToInt((float)max.x / chunkSize);
        int cyMax = Mathf.FloorToInt((float)max.y / chunkSize);
        int czMax = Mathf.FloorToInt((float)max.z / chunkSize);

        for (int cx = cxMin; cx <= cxMax; cx++)
        for (int cy = cyMin; cy <= cyMax; cy++)
        for (int cz = czMin; cz <= czMax; cz++)
        {
            Vector3Int c = new Vector3Int(cx, cy, cz);
            if (c.x < 0 || c.y < 0 || c.z < 0 ||
                c.x >= chunkCount.x || c.y >= chunkCount.y || c.z >= chunkCount.z)
                continue;

            if (chunks.TryGetValue(c, out VoxelChunk chunk))
            {
                bool hasSurface = chunk.Rebuild(updateCollider);
                if (!hasSurface)
                {
                    // Chunk vừa bị đào rỗng hoàn toàn -> huỷ để tiết kiệm.
                    chunks.Remove(c);
                    DestroyChunkObject(chunk);
                }
            }
            else
            {
                // Vùng trước đây trống nay có thể đã được đắp đất -> thử tạo chunk.
                CreateAndBuildChunk(c, updateCollider);
            }
        }
    }

    private void CreateAndBuildChunk(Vector3Int coord, bool updateCollider)
    {
        var go = new GameObject($"Chunk {coord.x},{coord.y},{coord.z}");
        go.transform.SetParent(transform, false);
        go.layer = gameObject.layer;
        var chunk = go.AddComponent<VoxelChunk>();
        chunk.Init(this, coord, chunkSize, terrainMaterial);

        bool hasSurface = chunk.Rebuild(updateCollider);
        if (hasSurface)
            chunks[coord] = chunk;
        else
            DestroyChunkObject(chunk);
    }

    private void DestroyChunkObject(VoxelChunk chunk)
    {
        if (chunk == null) return;
        if (Application.isPlaying) Destroy(chunk.gameObject);
        else DestroyImmediate(chunk.gameObject);
    }

    private void ClearWorld()
    {
        foreach (var kv in chunks)
            DestroyChunkObject(kv.Value);
        chunks.Clear();
        edits.Clear();

        // Dọn mọi child sót lại (ví dụ sau khi regenerate trong editor).
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
            if (child.GetComponent<VoxelChunk>() != null)
            {
                if (Application.isPlaying) Destroy(child);
                else DestroyImmediate(child);
            }
        }
    }

    // Helper cho boundary / brush: tâm world theo world-space.
    public Vector3 WorldCenter =>
        transform.TransformPoint((Vector3)worldSizeVoxels * 0.5f * VoxelScale);

    public int ActiveChunkCount => chunks.Count;
    public int EditCount => edits.Count;
}
