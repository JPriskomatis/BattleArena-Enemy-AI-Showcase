using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider hpImage;

    public void SetHealthbarValue(int current, int maxHealth)
    {
        if (hpImage != null)
        {
            hpImage.value = Mathf.Clamp01((float)current / maxHealth);
        }
    }

    private void LateUpdate()
    {
        hpImage.transform.LookAt(Camera.main.transform.position);
    }
}
