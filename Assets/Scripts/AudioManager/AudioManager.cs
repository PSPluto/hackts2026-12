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

    public void PlayShotSE2D(AudioClip shotSeClip)
    {
        if (shotSeClip == null)
        {
            Debug.LogError("SE clip is not assigned.", this);
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource component is missing.", this);
            return;
        }

        var oneShotObject = new GameObject($"2D SE - {shotSeClip.name}");
        oneShotObject.transform.SetParent(transform, false);

        var oneShotSource = oneShotObject.AddComponent<AudioSource>();
        oneShotSource.playOnAwake = false;
        oneShotSource.spatialBlend = 0f;
        oneShotSource.volume = audioSource.volume;
        oneShotSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        oneShotSource.PlayOneShot(shotSeClip);

        Destroy(oneShotObject, shotSeClip.length);
    }
}
