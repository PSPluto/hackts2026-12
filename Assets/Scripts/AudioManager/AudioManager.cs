using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    

    
    private AudioSource audioSource;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    // BGMの再生
    public void PlayGameBGM(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogError("BGM clip is not assigned.", this);
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource component is missing.", this);
            return;
        }

        audioSource.clip = clip;
        audioSource.spatialBlend = 0f;
        audioSource.loop = true; // ループさせる
        audioSource.Play();
    }

    // BGMの停止
    public void StopBGM()
    {
        audioSource.Stop();
    }

    // SE
    public void PlayShotSE(AudioClip shotSeClip,Vector3 position)
    {
        transform.position = position;
        audioSource.PlayOneShot(shotSeClip);
    }
}
