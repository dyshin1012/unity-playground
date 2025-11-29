using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 30;
    public TextMeshProUGUI timerText;

    private void Update()
    {
        timeRemaining -= Time.deltaTime;
        timerText.text = "Time : " + Mathf.Ceil(timeRemaining);
    }
}
