using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 地图数据 - ScriptableObject配置
    /// 定义地图的基本信息、区域划分和特殊点位置
    /// </summary>
    [CreateAssetMenu(fileName = "MapData", menuName = "Daotu/Map/MapData")]
    public class MapData : ScriptableObject
    {
        [Header("基本信息")]
        public string mapId;
        public string mapName;
        public string sceneName;
        public Vector2 mapSize = new Vector2(40f, 30f);

        [Header("区域配置")]
        public List<MapZone> zones;

        [Header("特殊点")]
        public Vector3 playerSpawnPoint;
        public List<Transform> npcSpawnPoints;
        public List<Transform> recoveryPoints;
        public List<Transform> warpPoints;

        [Header("地图边界")]
        public float boundaryLeft = -20f;
        public float boundaryRight = 20f;
        public float boundaryTop = 15f;
        public float boundaryBottom = -15f;

        /// <summary>
        /// 检查指定位置是否在地图边界内
        /// </summary>
        public bool IsWithinBounds(Vector3 position)
        {
            return position.x >= boundaryLeft && position.x <= boundaryRight &&
                   position.y >= boundaryBottom && position.y <= boundaryTop;
        }

        /// <summary>
        /// 获取包含指定位置的区域
        /// </summary>
        public MapZone GetZoneAtPosition(Vector2 position)
        {
            if (zones == null) return null;

            foreach (var zone in zones)
            {
                if (zone.zoneBounds.Contains(position))
                {
                    return zone;
                }
            }
            return null;
        }

        /// <summary>
        /// 获取指定类型的区域列表
        /// </summary>
        public List<MapZone> GetZonesByType(ZoneType type)
        {
            List<MapZone> result = new List<MapZone>();
            if (zones == null) return result;

            foreach (var zone in zones)
            {
                if (zone.zoneType == type)
                {
                    result.Add(zone);
                }
            }
            return result;
        }
    }
}
