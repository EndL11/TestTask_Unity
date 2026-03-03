using TMPro;
using UnityEngine;

namespace UI
{
    public class TimerUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text timerText;
        
        public void SetTime(float time)
        {
            timerText.text = time.ToString("00");
        }
    }
}