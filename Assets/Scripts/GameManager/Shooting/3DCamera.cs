using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("*** Camera Parameter ***")]
    public float sensitivity = 10f; // マウス感度
    [SerializeField] private float xRotLimit; //カメラの上下回転の制限
    [SerializeField] private float yRotLimit; //カメラの左右回転の制限

    private Vector2 lookInput; // マウスの移動量を格納する変数
    private float xRotation = 20f; // 垂直方向の回転角度
    private float yRotation = 60f; // 水平方向の回転角度

    void Start()
    {
        // マウスカーソルを画面中央にロックし、非表示にする
        Cursor.lockState = CursorLockMode.Locked;
        AudioManager.Instance.PlayGameBGM();
    }
    void Update()
    {
        // 移動量に感度と時間を掛ける
        float mouseX = lookInput.x * sensitivity * Time.deltaTime;
        float mouseY = lookInput.y * sensitivity * Time.deltaTime;

        // 垂直方向の回転（上下）
        xRotation -= mouseY;
        yRotation += mouseX;
        xRotation = Mathf.Clamp(xRotation, xRotLimit * -1, xRotLimit); // 上下の制限
        yRotation = Mathf.Clamp(yRotation, yRotLimit * -1, yRotLimit); // 左右の制限

        // カメラに回転を適用
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    // Input Systemの Action に紐づけて呼び出すメソッド
    public void OnLook(InputValue value)
    {
        // マウスの移動量（Delta）を取得
        lookInput = value.Get<Vector2>();
    }
}