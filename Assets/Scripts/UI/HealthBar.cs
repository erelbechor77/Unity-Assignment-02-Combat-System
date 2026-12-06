using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Health bar above a character's head (World Space Canvas).
// The Fill image is a "Filled" image (fillAmount 1 = full health), and the text shows "current / max".
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text valueText;

    private int shownHealth = -1;

    private void Awake()
    {
        if (health == null || fillImage == null || valueText == null)
        {
            Debug.LogError("HealthBar: Health, Fill Image or Value Text is not assigned in the Inspector.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        UpdateBar();
        KeepFacingForward();
    }

    // Updates the bar only when the health value changed.
    private void UpdateBar()
    {
        int current = health.GetCurrentHealth();
        if (current == shownHealth)
            return;

        int max = health.GetMaxHealth(); // FIX
        if (max <= 0) // FIX
            return; // FIX
        
        shownHealth = current;
        fillImage.fillAmount = (float)current / max;
        valueText.text = $"{current} / {max}"; // FIX
    }

    // The character flips its scale to turn around; flip the bar back so it never shows mirrored.
    private void KeepFacingForward()
    {
        if (transform.parent == null)
            return;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(transform.parent.lossyScale.x);
        transform.localScale = scale;
    }
}
