using Unity.Netcode;
using UnityEngine.UI;
using UnityEngine;

public class DisplayPlayerUI : MonoBehaviour
{
    [SerializeField] Image healthBar;
    const string HEALTH_BAR_NAME = "HealthBar";

    void Awake()
    {
        SetComponents();
    }
    
    void SetComponents()
    {
        healthBar = transform.Find(HEALTH_BAR_NAME).GetComponent<Image>();
    }

    public void SetHealthBarVolume(float volume)
    {
        healthBar.fillAmount = volume;
    }

}
