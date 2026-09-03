using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Một khối lập phương của thế giới voxel. Không tự lưu density —
/// nó lấy mẫu density trực tiếp từ VoxelWorld theo vùng của mình,
/// nhờ vậy không có vấn đề trùng lặp dữ liệu ở biên chunk.
/// </summary>
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class VoxelChunk : MonoBehaviour
{
    public Vector3Int Coord { get; private set; }
    public bool IsEmpty { get; private set; } = true;

    private VoxelWorld world;
    private int chunkSize;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;
    private Mesh mesh;

    // Buffer dùng lại giữa các lần rebuild để giảm GC.
    private static readonly List<Vector3> vertsBuffer = new List<Vector3>();
    private static readonly List<int> trisBuffer = new List<int>();

    public void Init(VoxelWorld world, Vector3Int coord, int chunkSize, Material material)
    {
        this.world = world;
        this.Coord = coord;
        this.chunkSize = chunkSize;

        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        meshCollider = GetComponent<MeshCollider>();
        if (meshCollider == null) meshCollider = gameObject.AddComponent<MeshCollider>();

        if (material != null) meshRenderer.sharedMaterial = material;

        mesh = new Mesh { name = $"Chunk_{coord.x}_{coord.y}_{coord.z}" };
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        meshFilter.sharedMesh = mesh;

        // Vị trí local = origin voxel * voxelScale; scale = voxelScale.
        transform.localPosition = (Vector3)(coord * chunkSize) * world.VoxelScale;
        transform.localScale = Vector3.one * world.VoxelScale;
    }

    /// <summary>
    /// Dựng lại mesh từ density hiện tại của world. Trả về true nếu chunk có bề mặt.
    /// updateCollider = false khi đang kéo brush liên tục (để tránh cost),
    /// gọi lại với true khi thả chuột.
    /// </summary>
    public bool Rebuild(bool updateCollider = true)
    {
        Vector3Int origin = Coord * chunkSize;

        MarchingCubes.Polygonise(world.SampleDensity, origin, chunkSize, vertsBuffer, trisBuffer);

        mesh.Clear();
        IsEmpty = trisBuffer.Count == 0;

        if (IsEmpty)
        {
            if (meshCollider != null) meshCollider.sharedMesh = null;
            return false;
        }

        mesh.SetVertices(vertsBuffer);
        mesh.SetTriangles(trisBuffer, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        if (updateCollider)
            RefreshCollider();

        return true;
    }

    /// <summary>Cập nhật collider — tách riêng vì bake collider khá đắt.</summary>
    public void RefreshCollider()
    {
        if (meshCollider == null) return;
        meshCollider.sharedMesh = null;
        if (!IsEmpty) meshCollider.sharedMesh = mesh;
    }
}
