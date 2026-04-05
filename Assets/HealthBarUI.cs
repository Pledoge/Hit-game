using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    private Slider slider;
    private float targetValue;
    public float smoothSpeed = 10f; // Faster lerp for better feedback

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
        }
    }

    public void Initialize(float maxValue, bool isRightToLeft)
    {
        if (slider == null) slider = GetComponent<Slider>();
        
        slider.maxValue = maxValue;
        slider.value = maxValue;
        targetValue = maxValue;
        
        slider.direction = isRightToLeft ? Slider.Direction.RightToLeft : Slider.Direction.LeftToRight;
    }

    public void SetHealth(float value)
    {
        targetValue = value;
    }

    void Update()
    {
        if (slider != null && !Mathf.Approximately(slider.value, targetValue))
        {
            slider.value = Mathf.Lerp(slider.value, targetValue, Time.deltaTime * smoothSpeed);
            // Snap if very close
            if (Mathf.Abs(slider.value - targetValue) < 0.01f) slider.value = targetValue;
        }
    }
}
