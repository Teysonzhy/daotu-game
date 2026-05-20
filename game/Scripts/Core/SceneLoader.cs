using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaotuGame.Core
{
    /// <summary>
    /// 场景加载器 - 管理场景切换与加载
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Header("Scene Names")]
        public string mainMenuScene = "MainMenu";
        public string loadingScene = "Loading";

        private string _targetScene;
        private bool _isLoading = false;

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

        public void LoadScene(string sceneName)
        {
            if (_isLoading) return;
            _targetScene = sceneName;
            _isLoading = true;
            SceneManager.LoadScene(loadingScene);
        }

        public void LoadSceneAsync(string sceneName)
        {
            if (_isLoading) return;
            _targetScene = sceneName;
            _isLoading = true;
            StartCoroutine(LoadSceneAsyncCoroutine());
        }

        private System.Collections.IEnumerator LoadSceneAsyncCoroutine()
        {
            SceneManager.LoadScene(loadingScene);
            yield return null;

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(_targetScene);
            asyncLoad.allowSceneActivation = false;

            while (asyncLoad.progress < 0.9f)
            {
                // 更新加载进度UI
                yield return null;
            }

            asyncLoad.allowSceneActivation = true;
            _isLoading = false;
        }

        public void LoadMainMenu()
        {
            LoadScene(mainMenuScene);
        }

        public void ReloadCurrentScene()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            LoadScene(currentScene.name);
        }
    }
}
