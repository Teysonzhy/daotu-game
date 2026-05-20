using UnityEngine;
using System.Collections.Generic;

namespace DaotuGame.Items
{
    /// <summary>
    /// 掉落条目 - 掉落表中的单条记录
    /// </summary>
    [System.Serializable]
    public class DropEntry
    {
        [Header("物品")]
        public ItemData itemData;  // 物品数据引用

        [Header("掉落参数")]
        public int weight = 100;   // 掉落权重（值越大，概率越高）
        public int minCount = 1;   // 最小掉落数量
        public int maxCount = 1;   // 最大掉落数量
    }

    /// <summary>
    /// 掉落表 - 定义敌人或宝箱的物品掉落规则
    /// 使用ScriptableObject，方便策划配置不同敌人的掉落内容
    /// </summary>
    [CreateAssetMenu(fileName = "NewDropTable", menuName = "Daotu/Items/DropTable")]
    public class DropTable : ScriptableObject
    {
        [Header("掉落表")]
        public List<DropEntry> dropEntries = new List<DropEntry>(); // 掉落条目列表

        [Header("掉落物预制体")]
        public GameObject dropItemPrefab; // 掉落物实体预制体（必须包含DropItem组件和Collider2D）

        [Header("生成设置")]
        public float dropSpreadRadius = 0.5f; // 掉落物散布半径
        public float dropOffsetY = 0.3f;      // 掉落物Y轴偏移（避免与地面重叠）

        /// <summary>
        /// 根据权重随机生成掉落物品列表
        /// 每个条目按照权重概率独立判定是否掉落
        /// </summary>
        /// <returns>生成的掉落物品列表（物品数据+数量）</returns>
        public List<(ItemData item, int count)> GenerateDrops()
        {
            List<(ItemData item, int count)> drops = new List<(ItemData, int)>();

            if (dropEntries == null || dropEntries.Count == 0)
                return drops;

            // 计算总权重
            int totalWeight = 0;
            foreach (DropEntry entry in dropEntries)
            {
                totalWeight += Mathf.Max(0, entry.weight);
            }

            if (totalWeight <= 0)
                return drops;

            // 对每个条目按权重概率判定
            foreach (DropEntry entry in dropEntries)
            {
                if (entry.itemData == null || entry.weight <= 0)
                    continue;

                // 随机判定是否掉落该物品
                int roll = Random.Range(0, totalWeight);
                if (roll < entry.weight)
                {
                    // 随机生成掉落数量（minCount ~ maxCount）
                    int count = Random.Range(entry.minCount, entry.maxCount + 1);
                    drops.Add((entry.itemData, count));
                }
            }

            return drops;
        }

        /// <summary>
        /// 在指定位置生成掉落物实体到场景中
        /// 敌人死亡时调用此方法
        /// </summary>
        /// <param name="spawnPosition">生成位置（敌人死亡位置）</param>
        public void SpawnDrops(Vector3 spawnPosition)
        {
            // 生成掉落列表
            List<(ItemData item, int count)> drops = GenerateDrops();

            if (drops == null || drops.Count == 0)
                return;

            // 检查预制体是否设置
            if (dropItemPrefab == null)
            {
                Debug.LogWarning("DropTable: 未设置掉落物预制体（dropItemPrefab），无法生成掉落物。");
                return;
            }

            // 检查预制体是否包含DropItem组件
            if (dropItemPrefab.GetComponent<DropItem>() == null)
            {
                Debug.LogError("DropTable: 掉落物预制体上缺少 DropItem 组件。");
                return;
            }

            // 为每个掉落物生成实体
            foreach (var (itemData, count) in drops)
            {
                SpawnDropItem(itemData, count, spawnPosition);
            }
        }

        /// <summary>
        /// 生成单个掉落物实体
        /// </summary>
        /// <param name="itemData">物品数据</param>
        /// <param name="count">数量</param>
        /// <param name="centerPosition">中心位置</param>
        private void SpawnDropItem(ItemData itemData, int count, Vector3 centerPosition)
        {
            // 计算随机散布位置
            Vector2 randomOffset = Random.insideUnitCircle * dropSpreadRadius;
            Vector3 spawnPos = centerPosition + new Vector3(randomOffset.x, randomOffset.y + dropOffsetY, 0f);

            // 实例化掉落物
            GameObject dropObj = Instantiate(dropItemPrefab, spawnPos, Quaternion.identity);
            dropObj.name = $"Drop_{itemData.itemName}_{count}";

            // 初始化掉落物数据
            DropItem dropItem = dropObj.GetComponent<DropItem>();
            if (dropItem != null)
            {
                dropItem.Initialize(itemData, count);
            }

            Debug.Log($"生成了掉落物: {itemData.itemName} x{count}，位置: {spawnPos}");
        }
    }
}
