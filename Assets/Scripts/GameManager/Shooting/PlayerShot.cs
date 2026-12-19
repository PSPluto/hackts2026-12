using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] private GameObject _BaseBulletPrefab;
    [SerializeField] private Transform _BulletSpawnPoint;
    
    public void OnAttack()
    {
        GameObject CurrentBullet = Instantiate(_BaseBulletPrefab, gameObject.transform.position, Quaternion.identity);
        AudioManager.Instance.PlayShotSE();
    }
}
