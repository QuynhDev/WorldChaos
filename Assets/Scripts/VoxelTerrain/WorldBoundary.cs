using UnityEngine;

/// <summary>
/// Tường chắn vật lý bao quanh giới hạn hiện tại của thế giới.
/// Người chơi không thể đi/terraform ra ngoài. Khi nâng cấp "tài nguyên không gian",
/// gọi SetLimit()/Expand() để mở rộng — dữ liệu địa hình không bị ảnh hưởng.
///
/// Giới hạn là một hình VUÔNG (half-extent tính theo world unit) quanh tâm.
/// </summary>
public class WorldBoundary : MonoBehaviour
{
    [Tooltip("Tâm giới hạn (world-space). Nếu để trống sẽ lấy tâm world của VoxelWorld.")]
    public Transform center;
    public VoxelWorld world;

    [Tooltip("Nửa cạnh của vùng cho phép hiện tại (world unit). VD 24 = vùng 48x48.")]
    public float limitHalfExtent = 24f;
    [Tooltip("Chiều cao tường.")]
    public float wallHeight = 60f;
    [Tooltip("Độ dày tường.")]
    public float wallThickness = 1f;
    [Tooltip("Hiển thị tường (material trong suốt tuỳ chọn). Tắt để tường vô hình.")]
    public bool showWalls = false;
    public Material wallMaterial;

    private Transform wallsRoot;
    private BoxCollider[] walls = new BoxCollider[4];
    private Vector3 CenterPos => center != null ? center.position
        : (world != null ? new Vector3(world.WorldCenter.x, 0f, world.WorldCenter.z) : transform.position);

    private void Awake()
    {
        BuildWalls();
        Apply();
    }

    private void BuildWalls()
    {
        if (wallsRoot != null) return;
        wallsRoot = new GameObject("Walls").transform;
        wallsRoot.SetParent(transform, false);

        for (int i = 0; i < 4; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Wall_" + i;
            go.transform.SetParent(wallsRoot, false);

            // Chỉ giữ collider trừ khi muốn hiện tường.
            var mr = go.GetComponent<MeshRenderer>();
            if (showWalls)
            {
                if (wallMaterial != null) mr.sharedMaterial = wallMaterial;
            }
            else
            {
                Destroy(mr);
                var mf = go.GetComponent<MeshFilter>();
                if (mf != null) Destroy(mf);
            }

            walls[i] = go.GetComponent<BoxCollider>();
        }
    }

    /// <summary>Đặt giới hạn mới (nửa cạnh, world unit) và cập nhật tường.</summary>
    public void SetLimit(float halfExtent)
    {
        limitHalfExtent = Mathf.Max(1f, halfExtent);
        Apply();
    }

    /// <summary>Mở rộng thêm delta world unit (dùng khi tiêu tài nguyên nâng cấp).</summary>
    public void Expand(float delta) => SetLimit(limitHalfExtent + delta);

    private void Apply()
    {
        if (wallsRoot == null) return;
        Vector3 c = CenterPos;
        float e = limitHalfExtent;
        float h = wallHeight;
        float t = wallThickness;
        float halfY = h * 0.5f;

        // +X, -X, +Z, -Z
        PlaceWall(0, c + new Vector3(e, halfY, 0), new Vector3(t, h, e * 2 + t));
        PlaceWall(1, c + new Vector3(-e, halfY, 0), new Vector3(t, h, e * 2 + t));
        PlaceWall(2, c + new Vector3(0, halfY, e), new Vector3(e * 2 + t, h, t));
        PlaceWall(3, c + new Vector3(0, halfY, -e), new Vector3(e * 2 + t, h, t));
    }

    private void PlaceWall(int i, Vector3 pos, Vector3 size)
    {
        if (walls[i] == null) return;
        var tr = walls[i].transform;
        tr.position = pos;
        tr.localScale = size;
    }

    /// <summary>Kiểm tra một điểm world-space có nằm trong vùng cho phép không (chỉ xét XZ).</summary>
    public bool Contains(Vector3 worldPos)
    {
        Vector3 c = CenterPos;
        return Mathf.Abs(worldPos.x - c.x) <= limitHalfExtent
            && Mathf.Abs(worldPos.z - c.z) <= limitHalfExtent;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 c = Application.isPlaying ? CenterPos
            : (center != null ? center.position : transform.position);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(c + Vector3.up * wallHeight * 0.5f,
            new Vector3(limitHalfExtent * 2, wallHeight, limitHalfExtent * 2));
    }
}
