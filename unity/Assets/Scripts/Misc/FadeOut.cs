using UnityEngine;
using System.Collections;

public class FadeOut : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float fadeDelay = 0f;
    [SerializeField] private bool fadeOnStart = true;
    [SerializeField] private CanvasGroup canvasGroup;

    private void Start()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        if (fadeOnStart)
        {
            StartCoroutine(FadeOutWithDelay());
        }
    }

    private IEnumerator FadeOutWithDelay()
    {
        yield return new WaitForSeconds(fadeDelay);
        StartFadeOut();
    }

    public void StartFadeOut()
    {
        StartCoroutine(FadeOutCoroutine());
    }

    private IEnumerator FadeOutCoroutine()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}
