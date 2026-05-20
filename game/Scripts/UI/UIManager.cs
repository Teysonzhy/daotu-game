using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Core;

namespace DaotuGame.UI
{
    /// <summary>
    /// UI管理器 - 管理所有UI界面
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("UI Panels")]
        public GameObject hudPanel;
        public GameObject inventoryPanel;
        public GameObject statsPanel;
        public GameObject pausePanel;
        public GameObject gameOverPanel;
        public GameObject victoryPanel;

        [Header("References")]
        public HUD hud;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        protected void Start()
        {
            HideAllPanels();
            ShowHUD();
        }

        public void ShowHUD()
        {
            if (hudPanel != null) hudPanel.SetActive(true);
        }

        public void HideHUD()
        {
            if (hudPanel != null) hudPanel.SetActive(false);
        }

        public void ToggleInventory()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            }
        }

        public void ToggleStats()
        {
            if (statsPanel != null)
            {
                statsPanel.SetActive(!statsPanel.activeSelf);
            }
        }

        public void ShowPauseMenu()
        {
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void HidePauseMenu()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void ShowGameOver()
        {
            HideAllPanels();
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }

        public void ShowVictory()
        {
            HideAllPanels();
            if (victoryPanel != null) victoryPanel.SetActive(true);
        }

        private void HideAllPanels()
        {
            if (inventoryPanel != null) inventoryPanel.SetActive(false);
            if (statsPanel != null) statsPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
        }

        public void UpdateHealthBar(int current, int max)
        {
            if (hud != null) hud.UpdateHealth(current, max);
        }

        public void UpdateExpBar(int current, int max)
        {
            if (hud != null) hud.UpdateExp(current, max);
        }

        public void UpdateLevel(int level)
        {
            if (hud != null) hud.UpdateLevel(level);
        }
    }
}
