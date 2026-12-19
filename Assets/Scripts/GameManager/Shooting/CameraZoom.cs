using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;
    private float _normalView;
    private float _zoomView;

    public void OnZoom(InputValue value)
    {
        Debug.Log("Zoom");
    }
}
