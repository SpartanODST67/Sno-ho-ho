using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [SerializeField] Image foregroundBar;

    public void UpdateBar(float curValue, float maxValue)
    {
        foregroundBar.fillAmount = Mathf.Clamp01(curValue / maxValue);
    }
}
