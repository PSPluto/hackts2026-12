using System.Collections;
using System.Linq;
using Card;
using TMPro;
using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] private GameObject _DefaultBulletPrefab;
    [SerializeField] private CardInventory _CardInventory;
    [SerializeField] private Transform _BulletSpawnPoint;
    [SerializeField] private AudioClip _ShotSound;
    [SerializeField] private TextMeshProUGUI countText;

    [Header("残りの行動数")] 
    [SerializeField] private int remainingActionCount = 12;
    
    private Coroutine coroutine;

    void Update()
    {
        countText.text = ($"のこり:{remainingActionCount}発");
    }

    public void OnAttack()
    {
        if (remainingActionCount <= 0)
        {
            return;
        }
        Debug.Log(AudioManager.Instance == null);
        Debug.Log(_ShotSound == null);
        AudioManager.Instance.PlayShotSE(_ShotSound, transform.position);
        if (_CardInventory.GetCountList() == 0)
        {
            var obj = Instantiate(_DefaultBulletPrefab, gameObject.transform.position,
                Quaternion.LookRotation(gameObject.transform.forward));
            Destroy(obj, 1f);
        }
        else
        {
            var obj = Instantiate(_CardInventory.UseCard().BulletPrefab.gameObject,
                gameObject.transform.position, Quaternion.LookRotation(gameObject.transform.forward));
            Destroy(obj, 1f);
        }

        remainingActionCount--;
        if (remainingActionCount <= 0)
        {
            coroutine = StartCoroutine(GameEndWait());
        }

        
    }
    private IEnumerator GameEndWait()
    {
        while (FindObjectsByType<GameObject>(FindObjectsSortMode.None).Count(n => n.CompareTag("Bullet")) > 0)
        {
            yield return new WaitForSeconds(1f);
        }

        Cursor.lockState = CursorLockMode.None;
        SceneTransitionManager.LoadScene("ResultScene");
    }
}