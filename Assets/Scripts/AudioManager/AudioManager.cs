using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("*** Audio Settings ***")]
    [SerializeField] private AudioClip GameBgmClip;
    [SerializeField] private AudioClip shotSeClip;
    
    private AudioSource audioSource;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // BGMの再生
    public void PlayGameBGM()
    {
        audioSource.clip = GameBgmClip;
        audioSource.loop = true; // ループさせる
        audioSource.Play();
    }

    // BGMの停止
    public void StopBGM()
    {
        audioSource.Stop();
    }

    // SE
    public void PlayShotSE()
    {
        audioSource.PlayOneShot(shotSeClip);
    }
}
