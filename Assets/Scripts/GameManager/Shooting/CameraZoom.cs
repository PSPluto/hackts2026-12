using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    [SerializeField] private Camera cam;
    private float ZoomView = 20f;
    private float NormalView = 60f;
    
    void Update()
    {
        var Value = Keyboard.current.spaceKey.isPressed;
        if (Value)
        {
            cam.fieldOfView = ZoomView;
        }
        else
        {
            cam.fieldOfView = NormalView;
        }
    }
}