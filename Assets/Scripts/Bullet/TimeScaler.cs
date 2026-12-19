using UnityEngine;

public class TimeScaler : MonoBehaviour
{
    [SerializeField] private float _timeScale;
    void Update()
    {
        Time.timeScale = _timeScale;
    }
}
