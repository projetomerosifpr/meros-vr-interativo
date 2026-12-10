using UnityEngine;

public class LightGuide : MonoBehaviour
{
    [SerializeField] private Light[] guideLights;
    private int currentIndex = 0;

    void Start()
    {
        foreach (var light in guideLights)
        {
            light.enabled = false;
        }
        guideLights[0].enabled = true;
    }

    public void ActivateNextLight()
    {
        if (currentIndex < guideLights.Length - 1)
        {
            guideLights[currentIndex].enabled = false;
            guideLights[currentIndex + 1].enabled = true;
            currentIndex++;
        }
    }
}
