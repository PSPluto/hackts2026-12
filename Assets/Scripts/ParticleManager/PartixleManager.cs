using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PartixleManager : MonoBehaviour
{
    public static PartixleManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Instance = this;
    }

    public void PlayParticle(GameObject particlePrefab, Vector3 position, Quaternion rotation, float DestroyTime)
    {
        GameObject particle = Instantiate(particlePrefab, position, rotation);
        Destroy(particle, DestroyTime);
    }
}