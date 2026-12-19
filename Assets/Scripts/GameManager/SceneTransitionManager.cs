using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    private const float FadeDuration = 0.35f;
    private static SceneTransitionManager _instance;

    private CanvasGroup _fadeCanvasGroup;
    private Image _fadeImage;
    private bool _isTransitioning;

    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("A scene name is required for a scene transition.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene '{sceneName}' is not enabled in the Build Settings.");
            return;
        }

        if (_instance == null)
        {
            var transitionObject = new GameObject(nameof(SceneTransitionManager));
            _instance = transitionObject.AddComponent<SceneTransitionManager>();
        }

        if (!_instance._isTransitioning)
        {
            _instance.StartCoroutine(_instance.TransitionToScene(sceneName));
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        CreateFadeOverlay();
    }

    private void CreateFadeOverlay()
    {
        var canvasObject = new GameObject(
            "FadeOverlay",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(GraphicRaycaster),
            typeof(CanvasGroup));
        canvasObject.transform.SetParent(transform, false);

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        _fadeCanvasGroup = canvasObject.GetComponent<CanvasGroup>();
        _fadeCanvasGroup.blocksRaycasts = false;

        var imageObject = new GameObject("Fade", typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(canvasObject.transform, false);

        var rectTransform = imageObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        _fadeImage = imageObject.GetComponent<Image>();
        _fadeImage.color = Color.clear;
    }

    private IEnumerator TransitionToScene(string sceneName)
    {
        _isTransitioning = true;
        _fadeCanvasGroup.blocksRaycasts = true;
        yield return FadeTo(1f);

        var loadOperation = SceneManager.LoadSceneAsync(sceneName);
        if (loadOperation == null)
        {
            Debug.LogError($"Failed to load scene '{sceneName}'.");
            yield return FadeTo(0f);
            _fadeCanvasGroup.blocksRaycasts = false;
            _isTransitioning = false;
            yield break;
        }

        yield return loadOperation;
        yield return FadeTo(0f);
        _fadeCanvasGroup.blocksRaycasts = false;
        _isTransitioning = false;
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        float startAlpha = _fadeImage.color.a;
        float elapsed = 0f;

        while (elapsed < FadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / FadeDuration);
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.SmoothStep(0f, 1f, progress));
            _fadeImage.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        _fadeImage.color = new Color(0f, 0f, 0f, targetAlpha);
    }
}
