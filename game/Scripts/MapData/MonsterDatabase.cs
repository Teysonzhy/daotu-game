using UnityEngine;
using System.Collections.Generic;
using DaotuGame.Items;
using DaotuGame.Player;

namespace DaotuGame.Map
{
    using DaotuGame.Enemy;

    /// <summary>
    /// 怪物类型枚举 - 用于怪物数据库分类
    /// </summary>
    public enum MonsterType
    {
        Normal,     // 普通怪
        Elite,      // 精英怪
        Boss,       // Boss
        MiniBoss    // 小Boss
    }

    /// <summary>
    /// 怪物数据库 - 存储所有怪物的基础配置
    /// </summary>
    [CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Daotu/MonsterDatabase")]
    public class MonsterDatabase : ScriptableObject
    {
        [Header("怪物列表")]
        public List<MonsterEntry> monsters = new List<MonsterEntry>();

        /// <summary>
        /// 根据ID获取怪物配置
        /// </summary>
        public MonsterEntry GetMonster(string monsterId)
        {
            return monsters.Find(m => m != null && m.monsterId == monsterId);
        }

        /// <summary>
        /// 根据ID检查怪物是否存在
        /// </summary>
        public bool HasMonster(string monsterId)
        {
            return monsters.Exists(m => m != null && m.monsterId == monsterId);
        }
    }

    /// <summary>
    /// 怪物条目 - 单个怪物的配置数据
    /// </summary>
    [System.Serializable]
    public class MonsterEntry
    {
        [Header("基本信息")]
        public string monsterId;
        public string monsterName;

        [Header("怪物类型")]
        public MonsterType type;       // 普通/精英/Boss
        public EnemyType enemyType;     // Enemy脚本中的枚举

        [Header("基础属性")]
        public int baseHealth = 30;
        public int baseAttack = 10;
        public int baseDefense = 5;
        public int baseExp = 15;

        [Header("弱点属性")]
        public FiveElement weakness = FiveElement.Metal;

        [Header("掉落配置")]
        public DropTable dropTable;

        [Header("图标")]
        public Sprite icon;
    }
}
