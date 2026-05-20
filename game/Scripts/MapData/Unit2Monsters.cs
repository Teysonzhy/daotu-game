using UnityEngine;
using System.Collections.Generic;
using DaotuGame.Enemy;
using DaotuGame.Player;

namespace DaotuGame.Map
{
    /// <summary>
    /// 第二单元怪物配置 - 五行混沌兽
    /// 包含五行混沌兽和五行混沌兽王（Boss）
    /// </summary>
    public static class Unit2Monsters
    {
        /// <summary>
        /// 获取第二单元五行混沌兽怪物数据库
        /// </summary>
        public static MonsterDatabase GetUnit2Database()
        {
            MonsterDatabase database = ScriptableObject.CreateInstance<MonsterDatabase>();

            // 混沌兽·金
            AddMetalChaosBeast(database);

            // 混沌兽·木
            AddWoodChaosBeast(database);

            // 混沌兽·水
            AddWaterChaosBeast(database);

            // 混沌兽·火
            AddFireChaosBeast(database);

            // 混沌兽·土
            AddEarthChaosBeast(database);

            // 五行混沌兽王（Boss）
            AddChaosBeastKing(database);

            return database;
        }

        #region 五行混沌兽配置

        /// <summary>
        /// 混沌兽·金 - 生命80，攻击18，弱点暗
        /// </summary>
        private static void AddMetalChaosBeast(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_METAL,
                monsterName = "混沌兽·金",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 80,
                baseAttack = 18,
                baseDefense = 10,
                baseExp = 40,
                weakness = FiveElement.Fire,  // 火克金
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        /// <summary>
        /// 混沌兽·木 - 生命100，攻击22，弱点金
        /// </summary>
        private static void AddWoodChaosBeast(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_WOOD,
                monsterName = "混沌兽·木",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 100,
                baseAttack = 22,
                baseDefense = 8,
                baseExp = 45,
                weakness = FiveElement.Metal,  // 金克木
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        /// <summary>
        /// 混沌兽·水 - 生命120，攻击20，弱点火
        /// </summary>
        private static void AddWaterChaosBeast(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_WATER,
                monsterName = "混沌兽·水",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 120,
                baseAttack = 20,
                baseDefense = 12,
                baseExp = 48,
                weakness = FiveElement.Earth,  // 土克水
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        /// <summary>
        /// 混沌兽·火 - 生命110，攻击28，弱点水
        /// </summary>
        private static void AddFireChaosBeast(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_FIRE,
                monsterName = "混沌兽·火",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 110,
                baseAttack = 28,
                baseDefense = 6,
                baseExp = 50,
                weakness = FiveElement.Water,  // 水克火
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        /// <summary>
        /// 混沌兽·土 - 生命150，攻击25，弱点木
        /// </summary>
        private static void AddEarthChaosBeast(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_EARTH,
                monsterName = "混沌兽·土",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 150,
                baseAttack = 25,
                baseDefense = 18,
                baseExp = 55,
                weakness = FiveElement.Wood,  // 木克土
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        /// <summary>
        /// 五行混沌兽王（Boss）- 生命800，攻击40
        /// 无弱点（五行平衡），需要综合五行策略
        /// </summary>
        private static void AddChaosBeastKing(MonsterDatabase database)
        {
            MonsterEntry entry = new MonsterEntry
            {
                monsterId = Unit2Maps.MONSTER_CHAOS_KING,
                monsterName = "五行混沌兽王",
                type = MonsterType.Boss,
                enemyType = EnemyType.Boss,
                baseHealth = 800,
                baseAttack = 40,
                baseDefense = 25,
                baseExp = 500,
                weakness = FiveElement.Metal,  // 五行平衡，无特定弱点，默认值
                dropTable = null,
                icon = null
            };
            database.monsters.Add(entry);
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 获取指定ID的怪物配置
        /// </summary>
        public static MonsterEntry GetMonsterEntry(string monsterId)
        {
            var database = GetUnit2Database();
            return database.GetMonster(monsterId);
        }

        /// <summary>
        /// 获取所有五行混沌兽怪物ID
        /// </summary>
        public static List<string> GetAllMonsterIds()
        {
            return new List<string>
            {
                Unit2Maps.MONSTER_CHAOS_METAL,
                Unit2Maps.MONSTER_CHAOS_WOOD,
                Unit2Maps.MONSTER_CHAOS_WATER,
                Unit2Maps.MONSTER_CHAOS_FIRE,
                Unit2Maps.MONSTER_CHAOS_EARTH,
                Unit2Maps.MONSTER_CHAOS_KING
            };
        }

        /// <summary>
        /// 获取普通怪物ID（不含Boss）
        /// </summary>
        public static List<string> GetNormalMonsterIds()
        {
            return new List<string>
            {
                Unit2Maps.MONSTER_CHAOS_METAL,
                Unit2Maps.MONSTER_CHAOS_WOOD,
                Unit2Maps.MONSTER_CHAOS_WATER,
                Unit2Maps.MONSTER_CHAOS_FIRE,
                Unit2Maps.MONSTER_CHAOS_EARTH
            };
        }

        /// <summary>
        /// 获取Boss怪物ID
        /// </summary>
        public static string GetBossMonsterId()
        {
            return Unit2Maps.MONSTER_CHAOS_KING;
        }

        /// <summary>
        /// 根据五行属性获取对应的混沌兽ID
        /// </summary>
        public static string GetChaosBeastIdByElement(FiveElement element)
        {
            return element switch
            {
                FiveElement.Metal => Unit2Maps.MONSTER_CHAOS_METAL,
                FiveElement.Wood => Unit2Maps.MONSTER_CHAOS_WOOD,
                FiveElement.Water => Unit2Maps.MONSTER_CHAOS_WATER,
                FiveElement.Fire => Unit2Maps.MONSTER_CHAOS_FIRE,
                FiveElement.Earth => Unit2Maps.MONSTER_CHAOS_EARTH,
                _ => Unit2Maps.MONSTER_CHAOS_METAL
            };
        }

        /// <summary>
        /// 获取五行混沌兽属性摘要（用于调试和UI显示）
        /// </summary>
        public static string GetMonsterSummary()
        {
            return "五行混沌兽配置:\n" +
                   $"  混沌兽·金: 生命80 攻击18 防御10 弱点火\n" +
                   $"  混沌兽·木: 生命100 攻击22 防御8 弱点金\n" +
                   $"  混沌兽·水: 生命120 攻击20 防御12 弱点土\n" +
                   $"  混沌兽·火: 生命110 攻击28 防御6 弱点水\n" +
                   $"  混沌兽·土: 生命150 攻击25 防御18 弱点木\n" +
                   $"  五行混沌兽王: 生命800 攻击40 防御25 (Boss)";
        }

        #endregion
    }
}
