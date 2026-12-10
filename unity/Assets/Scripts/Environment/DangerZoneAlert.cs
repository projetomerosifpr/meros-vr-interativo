using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class DangerZoneAlert : MonoBehaviour
{
    [SerializeField] private bool isPollution = false;
    [SerializeField] private Texture cardTexture;

    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            ProgressionControler._instance.IsInDangerZone++;
            
            if(isPollution)
            {
                ProgressionControler._instance.IsInPolution = true;
                UnityEngine.Debug.Log("Is in pollution");
                return;
            }
            else
            {
                ShowInfo._instance.ShowInfoOnVision(cardTexture);
                return;
            }            
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if(other == null)return;
        
        if(other.gameObject.CompareTag("Player"))
        {
            ProgressionControler._instance.IsInDangerZone--;

            if(isPollution)
            {
                ProgressionControler._instance.IsInPolution = true;
                return;
            }
            else
            {
                ShowInfo._instance.HideInfoOutVision();
                return;
            }
        }
    }
}
