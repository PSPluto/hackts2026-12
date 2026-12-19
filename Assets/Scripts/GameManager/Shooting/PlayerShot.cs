using System.Collections;
using System.Linq;
using Card;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] private GameObject _DefaultBulletPrefab;
    [SerializeField] private CardInventory _CardInventory;
    [SerializeField] private Transform _BulletSpawnPoint;
    [SerializeField] private AudioClip _ShotSound;

    [Header("残りの行動数")] 
    [SerializeField] private int remainingActionCount = 12;
    
    private Coroutine coroutine;

    public void OnAttack()
    {
        Debug.Log(AudioManager.Instance == null);
        Debug.Log(_ShotSound == null);
        AudioManager.Instance.PlayShotSE(_ShotSound, transform.position);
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

        remainingActionCount--;
        if (remainingActionCount <= 0)
        {
            coroutine = StartCoroutine(GameEndWait());
        }

        
    }
    private IEnumerator GameEndWait()
    {
        if (FindObjectsByType<GameObject>(FindObjectsSortMode.None).Count(n => n.CompareTag("Bullet") == true) == 0)
        {
            Cursor.lockState = CursorLockMode.None;

            SceneManager.LoadScene("Resultscene");
            yield break;
        } 
        yield return  new WaitForSeconds(0.2f);
        
    }
}