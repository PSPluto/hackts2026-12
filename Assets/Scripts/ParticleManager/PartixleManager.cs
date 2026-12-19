using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PartixleManager : MonoBehaviour
{
    public static PartixleManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null || Instance != this)
            Instance = this;
    }

    public void PlayParticle(GameObject particlePrefab, Vector3 position, float DestroyTime)
    {
        GameObject particle = Instantiate(particlePrefab, position,  Quaternion.identity);
        Destroy(particle, DestroyTime);
    }
}