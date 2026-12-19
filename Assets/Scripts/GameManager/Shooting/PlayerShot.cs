using Card;
using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] private GameObject _DefaultBulletPrefab;
    [SerializeField] private CardInventory _CardInventory;
    [SerializeField] private Transform _BulletSpawnPoint;

    public void OnAttack()
    {
        if (_CardInventory.GetCountList() == 0)
        {
            Instantiate(_DefaultBulletPrefab, gameObject.transform.position,
                Quaternion.LookRotation(gameObject.transform.forward));
        }
        else
        {
            Instantiate(_CardInventory.UseCard().BulletPrefab.gameObject,
                gameObject.transform.position, Quaternion.LookRotation(gameObject.transform.forward));
        }
    }
}
