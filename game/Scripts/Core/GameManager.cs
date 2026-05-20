using UnityEngine;
using DaotuGame.Player;

namespace DaotuGame.Core
{
    /// <summary>
    /// 游戏管理器 - 单例，管理游戏全局状态
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        public GameState CurrentState = GameState.MainMenu;

        [Header("References")]
        public PlayerController Player;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        protected void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            // 初始化游戏系统
            CurrentState = GameState.Playing;
        }

        public void PauseGame()
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
        }

        public void GameOver()
        {
            CurrentState = GameState.GameOver;
            // 触发游戏结束逻辑
        }

        public void Victory()
        {
            CurrentState = GameState.Victory;
            // 触发通关逻辑
        }
    }

    public enum GameState
    {
        MainMenu,
        Loading,
        Playing,
        Paused,
        GameOver,
        Victory
    }
}
