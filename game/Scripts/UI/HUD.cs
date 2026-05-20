using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;

namespace DaotuGame.UI
{
    /// <summary>
    /// HUD - 游戏主界面显示
    /// </summary>
    public class HUD : MonoBehaviour
    {
        [Header("Health")]
        public Slider healthBar;
        public Text healthText;

        [Header("Exp")]
        public Slider expBar;
        public Text expText;

        [Header("Level")]
        public Text levelText;

        [Header("Five Elements")]
        public Text metalText;
        public Text woodText;
        public Text waterText;
        public Text fireText;
        public Text earthText;

        [Header("Attribute Points")]
        public Text attributePointsText;
        public GameObject attributePanel;

        public void UpdateHealth(int current, int max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }
            if (healthText != null)
            {
                healthText.text = $"{current}/{max}";
            }
        }

        public void UpdateExp(int current, int max)
        {
            if (expBar != null)
            {
                expBar.maxValue = max;
                expBar.value = current;
            }
            if (expText != null)
            {
                expText.text = $"{current}/{max}";
            }
        }

        public void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }
        }

        public void UpdateFiveElements(int metal, int wood, int water, int fire, int earth)
        {
            if (metalText != null) metalText.text = metal.ToString();
            if (woodText != null) woodText.text = wood.ToString();
            if (waterText != null) waterText.text = water.ToString();
            if (fireText != null) fireText.text = fire.ToString();
            if (earthText != null) earthText.text = earth.ToString();
        }

        public void UpdateAttributePoints(int points)
        {
            if (attributePointsText != null)
            {
                attributePointsText.text = $"属性点: {points}";
            }
            if (attributePanel != null)
            {
                attributePanel.SetActive(points > 0);
            }
        }
    }
}
