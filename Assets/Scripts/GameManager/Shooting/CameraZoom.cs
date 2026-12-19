using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float zoomView = 20f;
    [SerializeField] private float normalView = 60f;
    [SerializeField, Min(0.01f)] private float smoothTime = 0.15f;

    private float _fovVelocity;

    void Update()
    {
        if (cam == null || Keyboard.current == null) return;

        float targetFov = Keyboard.current.spaceKey.isPressed ? zoomView : normalView;
        cam.fieldOfView = Mathf.SmoothDamp(cam.fieldOfView, targetFov, ref _fovVelocity, smoothTime);
    }
}