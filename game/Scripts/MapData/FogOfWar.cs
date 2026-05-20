using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace DaotuGame.Map
{
    /// <summary>
    /// 地图迷雾系统 - 管理地图迷雾覆盖与解锁
    /// 使用Texture2D作为迷雾遮罩，玩家探索过的区域变透明
    /// 完成关卡任务后解锁下一张地图，已解锁的地图可以传送
    /// </summary>
    public class FogOfWar : MonoBehaviour
    {
        [Header("迷雾设置")]
        public int fogResolutionX = 256;        // 迷雾纹理X分辨率
        public int fogResolutionY = 256;        // 迷雾纹理Y分辨率
        public float revealRadius = 3f;          // 玩家探索解锁半径
        public Color fogColor = new Color(0f, 0f, 0f, 0.85f);  // 迷雾颜色（半透明黑色）
        public float fogUpdateInterval = 0.2f;   // 迷雾更新间隔（秒）

        [Header("迷雾遮罩")]
        public SpriteRenderer fogRenderer;       // 迷雾遮罩SpriteRenderer

        // 迷雾纹理数据
        private Texture2D fogTexture;
        private Color[] fogPixels;
        private float mapWidth;
        private float mapHeight;
        // private float fogUpdateTimer = 0f; // 预留：控制迷雾更新频率

        // 是否已初始化
        private bool isInitialized = false;

        /// <summary>
        /// 初始化迷雾系统
        /// </summary>
        /// <param name="width">地图宽度</param>
        /// <param name="height">地图高度</param>
        public void InitializeFog(float width, float height)
        {
            mapWidth = width;
            mapHeight = height;

            // 创建迷雾纹理
            fogTexture = new Texture2D(fogResolutionX, fogResolutionY);
            fogTexture.filterMode = FilterMode.Bilinear;
            fogTexture.wrapMode = TextureWrapMode.Clamp;

            // 初始化所有像素为迷雾颜色
            fogPixels = new Color[fogResolutionX * fogResolutionY];
            for (int i = 0; i < fogPixels.Length; i++)
            {
                fogPixels[i] = fogColor;
            }
            fogTexture.SetPixels(fogPixels);
            fogTexture.Apply();

            // 创建或更新迷雾遮罩SpriteRenderer
            if (fogRenderer == null)
            {
                GameObject fogObj = new GameObject("FogOfWar");
                fogObj.transform.SetParent(transform);
                fogObj.transform.localPosition = new Vector3(0f, 0f, 1f);

                fogRenderer = fogObj.AddComponent<SpriteRenderer>();
            }

            // 设置遮罩大小覆盖地图
            fogRenderer.sprite = Sprite.Create(
                fogTexture,
                new Rect(0, 0, fogResolutionX, fogResolutionY),
                new Vector2(0.5f, 0.5f),
                100f
            );
            fogRenderer.transform.localScale = new Vector3(width, height, 1f);
            fogRenderer.sortingOrder = 100;

            isInitialized = true;
            Debug.Log($"[FogOfWar] 迷雾系统初始化完成 - 地图尺寸: {width}x{height}");
        }

        /// <summary>
        /// 更新迷雾 - 根据玩家位置解锁周围区域
        /// </summary>
        /// <param name="playerWorldPos">玩家世界坐标</param>
        public void UpdateFog(Vector2 playerWorldPos)
        {
            if (!isInitialized || fogPixels == null) return;

            // 将世界坐标转换为纹理坐标
            float normalX = (playerWorldPos.x / mapWidth + 0.5f);
            float normalY = (playerWorldPos.y / mapHeight + 0.5f);

            int centerX = Mathf.RoundToInt(normalX * fogResolutionX);
            int centerY = Mathf.RoundToInt(normalY * fogResolutionY);

            // 计算解锁半径对应的像素范围
            float pixelRadiusX = (revealRadius / mapWidth) * fogResolutionX;
            float pixelRadiusY = (revealRadius / mapHeight) * fogResolutionY;
            int radiusPixels = Mathf.RoundToInt(Mathf.Max(pixelRadiusX, pixelRadiusY));

            // 解锁玩家周围的区域（变透明）
            for (int y = -radiusPixels; y <= radiusPixels; y++)
            {
                for (int x = -radiusPixels; x <= radiusPixels; x++)
                {
                    int px = centerX + x;
                    int py = centerY + y;

                    if (px < 0 || px >= fogResolutionX || py < 0 || py >= fogResolutionY)
                        continue;

                    // 圆形范围检测
                    float dist = Mathf.Sqrt(x * x + y * y);
                    if (dist > radiusPixels) continue;

                    // 渐变透明度（边缘柔和过渡）
                    float alpha = Mathf.Clamp01(dist / radiusPixels);
                    int idx = py * fogResolutionX + px;

                    if (fogPixels[idx].a > alpha)
                    {
                        fogPixels[idx] = new Color(0f, 0f, 0f, alpha);
                    }
                }
            }

            fogTexture.SetPixels(fogPixels);
            fogTexture.Apply();
        }

        /// <summary>
        /// 解锁指定世界坐标区域的迷雾
        /// </summary>
        /// <param name="worldPos">世界坐标中心</param>
        /// <param name="radius">解锁半径</param>
        public void RevealArea(Vector2 worldPos, float radius)
        {
            if (!isInitialized || fogPixels == null) return;

            float normalX = (worldPos.x / mapWidth + 0.5f);
            float normalY = (worldPos.y / mapHeight + 0.5f);

            int centerX = Mathf.RoundToInt(normalX * fogResolutionX);
            int centerY = Mathf.RoundToInt(normalY * fogResolutionY);

            float pixelRadiusX = (radius / mapWidth) * fogResolutionX;
            float pixelRadiusY = (radius / mapHeight) * fogResolutionY;
            int radiusPixels = Mathf.RoundToInt(Mathf.Max(pixelRadiusX, pixelRadiusY));

            for (int y = -radiusPixels; y <= radiusPixels; y++)
            {
                for (int x = -radiusPixels; x <= radiusPixels; x++)
                {
                    int px = centerX + x;
                    int py = centerY + y;

                    if (px < 0 || px >= fogResolutionX || py < 0 || py >= fogResolutionY)
                        continue;

                    float dist = Mathf.Sqrt(x * x + y * y);
                    if (dist > radiusPixels) continue;

                    int idx = py * fogResolutionX + px;
                    fogPixels[idx] = Color.clear;
                }
            }

            fogTexture.SetPixels(fogPixels);
            fogTexture.Apply();
        }

        /// <summary>
        /// 重置迷雾（恢复全部覆盖）
        /// </summary>
        public void ResetFog()
        {
            if (fogPixels == null) return;

            for (int i = 0; i < fogPixels.Length; i++)
            {
                fogPixels[i] = fogColor;
            }

            fogTexture.SetPixels(fogPixels);
            fogTexture.Apply();
        }

        /// <summary>
        /// 设置迷雾可见性
        /// </summary>
        public void SetFogVisible(bool visible)
        {
            if (fogRenderer != null)
            {
                fogRenderer.enabled = visible;
            }
        }

        protected void OnDestroy()
        {
            if (fogTexture != null)
            {
                Destroy(fogTexture);
            }
        }
    }

    /// <summary>
    /// 迷雾管理器单例 - 管理所有地图的解锁状态
    /// 已解锁的地图可以传送，完成关卡任务后解锁下一张地图
    /// </summary>
    public class FogOfWarManager : MonoBehaviour
    {
        public static FogOfWarManager Instance { get; private set; }

        // 已解锁的地图列表
        private Dictionary<string, bool> unlockedMaps = new Dictionary<string, bool>();

        // 存档文件路径
        private const string UNLOCKED_MAPS_FILE = "unlocked_maps.json";

        // 事件
        public event System.Action<string> OnMapUnlocked;
        public event System.Action<string> OnMapLocked;

        protected void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadUnlockedMaps();
        }

        /// <summary>
        /// 解锁指定地图
        /// </summary>
        /// <param name="mapId">地图ID</param>
        public void UnlockMap(string mapId)
        {
            if (string.IsNullOrEmpty(mapId)) return;

            if (!unlockedMaps.ContainsKey(mapId) || !unlockedMaps[mapId])
            {
                unlockedMaps[mapId] = true;
                SaveUnlockedMaps();
                Debug.Log($"[FogOfWarManager] 地图已解锁: {mapId}");
                OnMapUnlocked?.Invoke(mapId);
            }
        }

        /// <summary>
        /// 锁定指定地图
        /// </summary>
        /// <param name="mapId">地图ID</param>
        public void LockMap(string mapId)
        {
            if (string.IsNullOrEmpty(mapId)) return;

            if (unlockedMaps.ContainsKey(mapId) && unlockedMaps[mapId])
            {
                unlockedMaps[mapId] = false;
                SaveUnlockedMaps();
                Debug.Log($"[FogOfWarManager] 地图已锁定: {mapId}");
                OnMapLocked?.Invoke(mapId);
            }
        }

        /// <summary>
        /// 检查指定地图是否已解锁
        /// </summary>
        /// <param name="mapId">地图ID</param>
        /// <returns>是否已解锁</returns>
        public bool IsMapUnlocked(string mapId)
        {
            if (string.IsNullOrEmpty(mapId)) return false;

            return unlockedMaps.ContainsKey(mapId) && unlockedMaps[mapId];
        }

        /// <summary>
        /// 获取所有已解锁的地图ID列表
        /// </summary>
        public List<string> GetUnlockedMapIds()
        {
            List<string> ids = new List<string>();
            foreach (var kvp in unlockedMaps)
            {
                if (kvp.Value)
                {
                    ids.Add(kvp.Key);
                }
            }
            return ids;
        }

        /// <summary>
        /// 获取所有已注册的地图ID列表（包含未解锁的）
        /// </summary>
        public List<string> GetAllMapIds()
        {
            List<string> ids = new List<string>();
            foreach (var kvp in unlockedMaps)
            {
                ids.Add(kvp.Key);
            }
            return ids;
        }

        /// <summary>
        /// 注册地图（初始状态为未解锁）
        /// </summary>
        /// <param name="mapId">地图ID</param>
        /// <param name="unlockedByDefault">是否默认解锁</param>
        public void RegisterMap(string mapId, bool unlockedByDefault = false)
        {
            if (string.IsNullOrEmpty(mapId)) return;

            if (!unlockedMaps.ContainsKey(mapId))
            {
                unlockedMaps[mapId] = unlockedByDefault;
                Debug.Log($"[FogOfWarManager] 注册地图: {mapId}, 默认解锁: {unlockedByDefault}");
            }
        }

        /// <summary>
        /// 保存已解锁的地图数据到本地文件
        /// </summary>
        public void SaveUnlockedMaps()
        {
            try
            {
                UnlockedMapsSaveData saveData = new UnlockedMapsSaveData();
                saveData.mapIds = new List<string>();

                foreach (var kvp in unlockedMaps)
                {
                    if (kvp.Value)
                    {
                        saveData.mapIds.Add(kvp.Key);
                    }
                }

                string json = JsonUtility.ToJson(saveData, true);
                string filePath = Path.Combine(Application.persistentDataPath, UNLOCKED_MAPS_FILE);
                File.WriteAllText(filePath, json);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[FogOfWarManager] 保存地图解锁数据失败: {e.Message}");
            }
        }

        /// <summary>
        /// 从本地文件加载已解锁的地图数据
        /// </summary>
        public void LoadUnlockedMaps()
        {
            try
            {
                string filePath = Path.Combine(Application.persistentDataPath, UNLOCKED_MAPS_FILE);

                if (!File.Exists(filePath))
                {
                    Debug.Log("[FogOfWarManager] 未找到地图解锁存档，使用默认数据");
                    return;
                }

                string json = File.ReadAllText(filePath);
                UnlockedMapsSaveData saveData = JsonUtility.FromJson<UnlockedMapsSaveData>(json);

                if (saveData == null || saveData.mapIds == null) return;

                // 先清空现有数据
                unlockedMaps.Clear();

                // 加载已解锁的地图
                foreach (string mapId in saveData.mapIds)
                {
                    unlockedMaps[mapId] = true;
                }

                Debug.Log($"[FogOfWarManager] 已加载 {saveData.mapIds.Count} 个已解锁地图");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[FogOfWarManager] 加载地图解锁数据失败: {e.Message}");
            }
        }

        /// <summary>
        /// 重置所有地图解锁状态
        /// </summary>
        public void ResetAllMaps()
        {
            unlockedMaps.Clear();
            SaveUnlockedMaps();
            Debug.Log("[FogOfWarManager] 所有地图解锁状态已重置");
        }

        /// <summary>
        /// 地图解锁存档数据结构
        /// </summary>
        [System.Serializable]
        private class UnlockedMapsSaveData
        {
            public List<string> mapIds;
        }
    }
}
