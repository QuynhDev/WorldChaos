using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Công cụ terraform: raycast từ camera, chuột trái ĐÀO, chuột phải ĐẮP.
/// Chỉ cho phép chỉnh sửa bên trong giới hạn (WorldBoundary).
///
/// Dùng New Input System (Mouse.current) để khớp với InputManager sẵn có của dự án.
/// Gắn script này lên một object bất kỳ, kéo VoxelWorld + Camera vào Inspector.
/// </summary>
public class TerraformBrush : MonoBehaviour
{
    [Header("Tham chiếu")]
    public VoxelWorld world;
    public Camera cam;
    [Tooltip("Tuỳ chọn: chặn terraform ngoài giới hạn.")]
    public WorldBoundary boundary;

    [Header("Brush")]
    public float radius = 3f;
    public float strength = 3f;
    [Tooltip("Khoảng cách raycast tối đa (world unit).")]
    public float maxDistance = 100f;
    [Tooltip("Layer của địa hình để raycast. Để 'Everything' nếu chưa chắc.")]
    public LayerMask terrainMask = ~0;

    [Header("Điều khiển")]
    [Tooltip("Nếu bật, ray bắn từ tâm màn hình (kiểu FPS). Nếu tắt, bắn theo con trỏ chuột.")]
    public bool aimFromScreenCenter = true;
    [Tooltip("Lăn chuột để đổi bán kính brush.")]
    public bool scrollToResize = true;
    public float minRadius = 1f;
    public float maxRadius = 8f;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || world == null || cam == null) return;

        if (scrollToResize)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
                radius = Mathf.Clamp(radius + Mathf.Sign(scroll) * 0.5f, minRadius, maxRadius);
        }

        bool dig = mouse.leftButton.isPressed;
        bool build = mouse.rightButton.isPressed;
        if (!dig && !build) return;

        if (!TryGetAimHit(mouse, out RaycastHit hit)) return;

        // Chặn ngoài giới hạn.
        if (boundary != null && !boundary.Contains(hit.point)) return;

        // Nhích điểm tác động vào trong bề mặt một chút theo hướng ngược normal,
        // để brush "cắn" vào đất khi đào và bám mặt khi đắp.
        Vector3 p = hit.point;
        if (dig)
            world.Dig(p - hit.normal * 0.5f, radius, strength * Time.deltaTime * 10f);
        else
            world.Build(p + hit.normal * 0.5f, radius, strength * Time.deltaTime * 10f);
    }

    private bool TryGetAimHit(Mouse mouse, out RaycastHit hit)
    {
        Ray ray;
        if (aimFromScreenCenter)
            ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f));
        else
            ray = cam.ScreenPointToRay(mouse.position.ReadValue());

        return Physics.Raycast(ray, out hit, maxDistance, terrainMask, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        if (cam == null) return;
        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, terrainMask))
        {
            Gizmos.color = new Color(1f, 0.6f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(hit.point, radius);
        }
    }
}
