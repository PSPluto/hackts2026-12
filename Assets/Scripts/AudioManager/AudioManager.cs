using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField, Range(0f, 1f)] private float bgmDuckVolume = 0.2f;
    [SerializeField, Min(0f)] private float bgmDuckFadeDuration = 0.08f;

    private AudioSource audioSource;
    private Coroutine bgmDuckCoroutine;
    private float bgmVolumeBeforeDuck;
    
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

        if (bgmDuckCoroutine == null)
        {
            bgmVolumeBeforeDuck = audioSource.volume;
        }
        else
        {
            StopCoroutine(bgmDuckCoroutine);
        }

        bgmDuckCoroutine = StartCoroutine(DuckBgm(shotSeClip.length));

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

    private IEnumerator DuckBgm(float duration)
    {
        yield return FadeBgmVolume(bgmVolumeBeforeDuck * bgmDuckVolume);
        yield return new WaitForSecondsRealtime(duration);
        yield return FadeBgmVolume(bgmVolumeBeforeDuck);
        bgmDuckCoroutine = null;
    }

    private IEnumerator FadeBgmVolume(float targetVolume)
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < bgmDuckFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / bgmDuckFadeDuration);
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, progress);
            yield return null;
        }

        audioSource.volume = targetVolume;
    }
}
