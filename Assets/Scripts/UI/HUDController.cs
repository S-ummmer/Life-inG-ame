using UnityEngine;
using UnityEngine.UI;
using DreamFarm.Core;

namespace DreamFarm.UI
{
    /// <summary>
    /// HUD 控制器 - 显示金币、时间、体力等信息
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("金币显示")]
        public Text goldText;

        [Header("时间显示")]
        public Text timeText;
        public Text seasonText;
        public Text dayText;

        [Header("体力显示")]
        public Slider staminaSlider;
        public Text staminaText;

        private int _currentGold = 1000;
        private int _currentStamina = 100;

        private void Start()
        {
            // 订阅事件
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTimeChanged += UpdateTimeDisplay;
                GameManager.Instance.OnDayChanged += UpdateDayDisplay;
                GameManager.Instance.OnSeasonChanged += UpdateSeasonDisplay;
            }
        }

        private void OnDestroy()
        {
            // 取消订阅
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnTimeChanged -= UpdateTimeDisplay;
                GameManager.Instance.OnDayChanged -= UpdateDayDisplay;
                GameManager.Instance.OnSeasonChanged -= UpdateSeasonDisplay;
            }
        }

        public void SetGold(int gold)
        {
            _currentGold = gold;
            if (goldText != null)
            {
                goldText.text = gold.ToString();
            }
        }

        public void SetStamina(int stamina)
        {
            _currentStamina = stamina;
            if (staminaSlider != null)
            {
                staminaSlider.value = (float)stamina / 100f;
            }
            if (staminaText != null)
            {
                staminaText.text = $"{stamina}/100";
            }
        }

        private void UpdateTimeDisplay(float time)
        {
            if (timeText != null)
            {
                int hours = (int)time;
                int minutes = (int)((time - hours) * 60);
                timeText.text = $"{hours:D2}:{minutes:D2}";
            }
        }

        private void UpdateDayDisplay(int day)
        {
            if (dayText != null)
            {
                dayText.text = $"Day {day}";
            }
        }

        private void UpdateSeasonDisplay(GameManager.Season season)
        {
            if (seasonText != null)
            {
                seasonText.text = season.ToString();
            }
        }
    }
}
