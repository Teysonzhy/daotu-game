using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 地图分区
    /// </summary>
    [System.Serializable]
    public class MapZone
    {
        [Header("区域信息")]
        public string zoneName;
        public ZoneType zoneType;

        [Header("区域边界")]
        public Rect zoneBounds;

        [Header("怪物刷新")]
        public List<MonsterSpawnData> monsterSpawns;

        [Header("NPC位置")]
        public List<Transform> npcPositions;
    }
}
