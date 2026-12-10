using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowInfo : MonoBehaviour
{
    public static ShowInfo _instance;

    [SerializeField] private GameObject info;
    private RawImage infoImage;

    [SerializeField] private float fadeDelay = 0.5f;
    [SerializeField] private float fadeDuration = 1.5f;
    private Coroutine fadeCoroutine;
    
    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        infoImage = info.GetComponent<RawImage>();
    }

    public void ShowInfoOnVision(Texture cardTexture)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        info.SetActive(true);
        infoImage.color = new Color(infoImage.color.r, infoImage.color.g, infoImage.color.b, 1f); 
        infoImage.texture = cardTexture;
    }

    public void HideInfoOutVision()
    {
        fadeCoroutine = StartCoroutine(FadeOutInfo());
    }

    private IEnumerator FadeOutInfo()
    {
        infoImage.color = new Color(infoImage.color.r, infoImage.color.g, infoImage.color.b, 1f); 
        yield return new WaitForSeconds(fadeDelay);

        float elapsedTime = 0f;

        Color initialColor = infoImage.color;
        Color targetColor = new Color(initialColor.r, initialColor.g, initialColor.b, 0f);

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);
            infoImage.color = Color.Lerp(initialColor, targetColor, t);
            yield return null;
        }

        info.SetActive(false); // Desativa o objeto após o fade-out
    }
}
