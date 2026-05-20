using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    /// <summary>
    /// 刷怪类型
    /// </summary>
    public enum SpawnType
    {
        Fixed,      // 固定点刷新
        RandomArea, // 随机区域刷新
        Patrol,     // 巡逻刷新
        Elite,      // 精英刷新
        Boss        // Boss刷新
    }

    /// <summary>
    /// 怪物刷新配置
    /// </summary>
    [System.Serializable]
    public class MonsterSpawnData
    {
        [Header("怪物信息")]
        public string monsterId;
        public string monsterName;

        [Header("等级配置")]
        public int baseLevel = 1;

        [Header("数量配置")]
        public int maxCount = 5;

        [Header("刷新配置")]
        public float spawnInterval = 30f;
        public SpawnType spawnType;
        public Vector2 spawnCenter;      // 刷新中心点
        public float spawnRadius = 3f;   // 刷新范围
        public bool autoSpawn = true;    // 是否自动刷新

        [Header("固定刷新点")]
        public List<Vector2> fixedSpawnPoints; // 固定刷新点列表
    }
}
