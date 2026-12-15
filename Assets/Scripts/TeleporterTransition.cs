using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider))]
public sealed class TeleporterTransition : MonoBehaviour
{
    [SerializeField] private string destinationScenePath = "Assets/Scenes/Level2.unity";
    [SerializeField, Min(0f)] private float fadeDuration = 1f;

    private static bool transitionInProgress;

    private void OnTriggerEnter(Collider other)
    {
        if (transitionInProgress || other.GetComponentInParent<CharacterController>() == null)
        {
            return;
        }

        if (SceneUtility.GetBuildIndexByScenePath(destinationScenePath) < 0)
        {
            Debug.LogError($"Teleporter destination '{destinationScenePath}' is not included in Build Settings.", this);
            return;
        }

        transitionInProgress = true;

        var transitionObject = new GameObject(nameof(SceneFadeTransitionRunner));
        DontDestroyOnLoad(transitionObject);
        transitionObject.AddComponent<SceneFadeTransitionRunner>()
            .Begin(destinationScenePath, fadeDuration);
    }

    internal static void CompleteTransition()
    {
        transitionInProgress = false;
    }
}

internal sealed class SceneFadeTransitionRunner : MonoBehaviour
{
    private Canvas canvas;
    private CanvasGroup fadeGroup;
    private bool warnedAboutMissingCamera;

    public void Begin(string scenePath, float duration)
    {
        CreateOverlay();
        StartCoroutine(LoadScene(scenePath, duration));
    }

    private void CreateOverlay()
    {
        var canvasObject = new GameObject(
            "Fade Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        canvas = canvasObject.GetComponent<Canvas>();
        canvas.sortingOrder = short.MaxValue;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        var overlayObject = new GameObject(
            "Fade Overlay",
            typeof(RectTransform),
            typeof(CanvasGroup),
            typeof(RawImage));
        overlayObject.transform.SetParent(canvasObject.transform, false);

        var rect = overlayObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var image = overlayObject.GetComponent<RawImage>();
        image.texture = Texture2D.whiteTexture;
        image.color = Color.black;

        fadeGroup = overlayObject.GetComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.interactable = true;

        ConfigureCanvasCamera();
    }

    private IEnumerator LoadScene(string scenePath, float duration)
    {
        yield return FadeTo(1f, duration);

        var operation = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        if (operation == null)
        {
            Debug.LogError($"Could not start loading teleporter destination '{scenePath}'.", this);
            yield return FadeTo(0f, duration);
            Finish();
            yield break;
        }

        while (!operation.isDone)
        {
            yield return null;
        }

        ConfigureCanvasCamera();
        yield return FadeTo(0f, duration);
        Finish();
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        var startAlpha = fadeGroup.alpha;
        if (duration <= 0f)
        {
            fadeGroup.alpha = targetAlpha;
            yield break;
        }

        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
    }

    private void ConfigureCanvasCamera()
    {
        var mainCamera = Camera.main;
        if (mainCamera == null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = null;

            if (!warnedAboutMissingCamera)
            {
                Debug.LogWarning("No MainCamera is available for the fade; using screen-space overlay rendering.", this);
                warnedAboutMissingCamera = true;
            }

            return;
        }

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = mainCamera;
        canvas.planeDistance = Mathf.Max(mainCamera.nearClipPlane + 0.1f, 0.5f);
    }

    private void Finish()
    {
        TeleporterTransition.CompleteTransition();
        Destroy(gameObject);
    }
}
