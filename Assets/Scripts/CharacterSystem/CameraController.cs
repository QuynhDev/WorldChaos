using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class CameraController : MonoBehaviour
{
    private const float EPSILON = 0.01f;

    [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
    public GameObject CinemachineCameraTarget;
    [Tooltip("How far in degrees can you move the camera up")]
    public float TopClamp = 70.0f;
    [Tooltip("How far in degrees can you move the camera down")]
    public float BottomClamp = -30.0f;
    [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
    public float CameraAngleOverride = 0.0f;
    [Tooltip("For locking the camera position on all axis")]
    public bool LockCameraPosition = false;

    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;

    public float CameraYaw => _cinemachineTargetYaw;

    private void Awake()
    {
        if (CinemachineCameraTarget == null)
        {
            Debug.LogWarning("CinemachineCameraTarget not assigned!"); 
        }
    }

    private void LateUpdate()
    {
        if (CinemachineCameraTarget && InputManager.Instance)
        {
            CameraRotation();
        }
    }

    private void CameraRotation()
    {
        // if there is an input and camera position is not fixed
        if (InputManager.Instance.LookInput.sqrMagnitude >= EPSILON && !LockCameraPosition)
        {
            _cinemachineTargetYaw += InputManager.Instance.LookInput.x;
            _cinemachineTargetPitch -= InputManager.Instance.LookInput.y;
        }

        // clamp our rotations so our values are limited 360 degrees
        _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
        _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

        // Cinemachine will follow this target
        CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
            _cinemachineTargetYaw, 0.0f);
    }

    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }
}
