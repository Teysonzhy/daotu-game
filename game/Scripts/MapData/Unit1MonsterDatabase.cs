using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Map
{
    using DaotuGame.Enemy;
    using DaotuGame.Player;
    using DaotuGame.Items;

    /// <summary>
    /// 第一单元怪物数据库配置
    /// 提供Unit 1中所有怪物的静态配置
    /// 第一单元敌人：原始兽系列（6种）
    /// </summary>
    public static class Unit1MonsterDatabase
    {
        /// <summary>
        /// 获取第一单元怪物数据库
        /// </summary>
        public static MonsterDatabase GetUnit1Database()
        {
            MonsterDatabase database = ScriptableObject.CreateInstance<MonsterDatabase>();

            // 原始兽_幼体（普通怪物，1-3级）
            MonsterEntry primalYoung = new MonsterEntry
            {
                monsterId = "primal_beast_young",
                monsterName = "原始兽_幼体",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 25,
                baseAttack = 8,
                baseDefense = 3,
                baseExp = 12,
                weakness = FiveElement.Fire,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalYoung);

            // 原始兽_成年（普通怪物，3-5级）
            MonsterEntry primalAdult = new MonsterEntry
            {
                monsterId = "primal_beast_adult",
                monsterName = "原始兽_成年",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 40,
                baseAttack = 12,
                baseDefense = 5,
                baseExp = 20,
                weakness = FiveElement.Fire,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalAdult);

            // 原始兽_游荡者（普通怪物，5-8级）
            MonsterEntry primalWanderer = new MonsterEntry
            {
                monsterId = "primal_beast_wanderer",
                monsterName = "原始兽_游荡者",
                type = MonsterType.Normal,
                enemyType = EnemyType.Normal,
                baseHealth = 55,
                baseAttack = 15,
                baseDefense = 7,
                baseExp = 30,
                weakness = FiveElement.Fire,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalWanderer);

            // 原始兽_狂暴者（精英怪物，7-10级）
            MonsterEntry primalBerserker = new MonsterEntry
            {
                monsterId = "primal_beast_berserker",
                monsterName = "原始兽_狂暴者",
                type = MonsterType.Elite,
                enemyType = EnemyType.Elite,
                baseHealth = 100,
                baseAttack = 20,
                baseDefense = 10,
                baseExp = 60,
                weakness = FiveElement.Fire,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalBerserker);

            // 原始兽_兽王（精英怪物，9-12级）
            MonsterEntry primalKing = new MonsterEntry
            {
                monsterId = "primal_beast_king",
                monsterName = "原始兽_兽王",
                type = MonsterType.Elite,
                enemyType = EnemyType.Elite,
                baseHealth = 150,
                baseAttack = 25,
                baseDefense = 15,
                baseExp = 90,
                weakness = FiveElement.Fire,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalKing);

            // 原始兽潮首领（Boss，10级）
            MonsterEntry primalBoss = new MonsterEntry
            {
                monsterId = "primal_beast_boss",
                monsterName = "原始兽潮首领",
                type = MonsterType.Boss,
                enemyType = EnemyType.Boss,
                baseHealth = 400,
                baseAttack = 30,
                baseDefense = 20,
                baseExp = 300,
                weakness = FiveElement.Metal,
                dropTable = null,
                icon = null
            };
            database.monsters.Add(primalBoss);

            return database;
        }

        /// <summary>
        /// 获取指定ID的怪物配置
        /// </summary>
        public static MonsterEntry GetMonsterEntry(string monsterId)
        {
            var database = GetUnit1Database();
            return database.GetMonster(monsterId);
        }

        /// <summary>
        /// 获取怪物等级范围
        /// </summary>
        public static Vector2Int GetMonsterLevelRange(string monsterId)
        {
            switch (monsterId)
            {
                case "primal_beast_young":
                    return new Vector2Int(1, 3);
                case "primal_beast_adult":
                    return new Vector2Int(3, 5);
                case "primal_beast_wanderer":
                    return new Vector2Int(5, 8);
                case "primal_beast_berserker":
                    return new Vector2Int(7, 10);
                case "primal_beast_king":
                    return new Vector2Int(9, 12);
                case "primal_beast_boss":
                    return new Vector2Int(10, 10);
                default:
                    return new Vector2Int(1, 1);
            }
        }

        /// <summary>
        /// 获取怪物外观颜色（棕色/灰色系）
        /// </summary>
        public static Color GetMonsterColor(string monsterId)
        {
            switch (monsterId)
            {
                case "primal_beast_young":
                    return new Color(0.55f, 0.4f, 0.25f);  // 浅棕色
                case "primal_beast_adult":
                    return new Color(0.45f, 0.35f, 0.25f);  // 中棕色
                case "primal_beast_wanderer":
                    return new Color(0.4f, 0.4f, 0.35f);    // 灰棕色
                case "primal_beast_berserker":
                    return new Color(0.6f, 0.25f, 0.15f);   // 红棕色
                case "primal_beast_king":
                    return new Color(0.35f, 0.3f, 0.25f);   // 深棕色
                case "primal_beast_boss":
                    return new Color(0.25f, 0.2f, 0.15f);   // 深褐色
                default:
                    return new Color(0.5f, 0.4f, 0.3f);
            }
        }
    }
}
