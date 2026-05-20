using UnityEngine;
using System.Collections.Generic;
using DaotuGame.Core;

namespace DaotuGame.Enemy
{
    /// <summary>
    /// 敌人生成器 - 管理敌人的生成
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [System.Serializable]
        public class SpawnPoint
        {
            public Transform location;
            public string enemyTag;
            public int maxCount = 5;
            public float spawnInterval = 5f;
            public float spawnRadius = 2f;
            [HideInInspector] public int currentCount = 0;
            [HideInInspector] public float timer = 0f;
        }

        [Header("Spawn Points")]
        public List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

        [Header("Boss")]
        public Transform bossSpawnPoint;
        public string bossTag;
        public bool bossSpawned = false;

        private void Update()
        {
            foreach (var sp in spawnPoints)
            {
                if (sp.currentCount >= sp.maxCount) continue;

                sp.timer += Time.deltaTime;
                if (sp.timer >= sp.spawnInterval)
                {
                    SpawnEnemy(sp);
                    sp.timer = 0f;
                }
            }
        }

        private void SpawnEnemy(SpawnPoint sp)
        {
            Vector2 randomOffset = Random.insideUnitCircle * sp.spawnRadius;
            Vector3 spawnPos = sp.location.position + (Vector3)randomOffset;

            GameObject enemy = DaotuGame.Core.ObjectPool.Instance.Spawn(sp.enemyTag, spawnPos);
            if (enemy != null)
            {
                sp.currentCount++;

                var enemyBase = enemy.GetComponent<EnemyBase>();
                if (enemyBase != null)
                {
                    // 监听敌人死亡，减少计数
                    enemyBase.OnDeath.AddListener(() => sp.currentCount--);
                }
            }
        }

        public void SpawnBoss()
        {
            if (bossSpawned) return;

            Vector3 spawnPos = bossSpawnPoint != null ? bossSpawnPoint.position : transform.position;
            GameObject boss = DaotuGame.Core.ObjectPool.Instance.Spawn(bossTag, spawnPos);

            if (boss != null)
            {
                bossSpawned = true;
            }
        }

        public void ClearAllEnemies()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (var enemy in enemies)
            {
                Destroy(enemy);
            }
        }
    }
}
