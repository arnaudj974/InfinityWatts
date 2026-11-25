using UnityEngine;
using UnityEngine.UI;

public class ElecSlider : MonoBehaviour
{
    Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();
    }

    public void SetMaxValue(int max)
    {
        slider.maxValue = max;
    }

    public void SetValue(int val)
    {
        slider.value = val;
    }

}
