using UnityEngine;
using UnityEngine.Events;
using DaotuGame.Player;
using DaotuGame.Items;
using DaotuGame.Quest;

namespace DaotuGame.Enemy
{
    /// <summary>
    /// 敌人基类 - 所有敌人的基础
    /// </summary>
    public class EnemyBase : MonoBehaviour
    {
        [Header("Stats")]
        public string enemyName;
        public int maxHealth = 50;
        public int currentHealth;
        public int attack = 10;
        public int defense = 5;
        public int expReward = 20;

        [Header("Type")]
        public EnemyType enemyType;
        public FiveElement weakness; // 弱点属性

        [Header("Drop")]
        public DropTable dropTable; // 掉落表引用

        [Header("重生设置")]
        public float respawnDelay = 5f;
        public bool canRespawn = true;

        [Header("Components")]
        protected Rigidbody2D _rb;

        [Header("State")]
        public bool isDead = false;

        // 事件
        public UnityEvent OnDeath; // 敌人死亡时触发

        private Vector3 _spawnPosition;
        internal bool _isRespawning = false;

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            currentHealth = maxHealth;
            _spawnPosition = transform.position;
        }

        /// <summary>
        /// 设置掉落表
        /// </summary>
        /// <param name="table">掉落表</param>
        public void SetDropTable(DropTable table)
        {
            dropTable = table;
        }

        public virtual void TakeDamage(int damage, FiveElement attackElement = FiveElement.Metal)
        {
            if (isDead) return;

            // 弱点判定
            if (attackElement == weakness)
            {
                damage = (int)(damage * 1.5f);
            }

            damage = Mathf.Max(1, damage - defense / 2);
            currentHealth -= damage;

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;

            // 触发死亡事件
            OnDeath?.Invoke();

            // 掉落物品
            DropLoot();

            // 给玩家经验
            var player = UnityEngine.Object.FindObjectOfType<Player.PlayerStats>();
            if (player != null)
            {
                player.AddExp(expReward);
            }

            // 通知教程系统
            var tutorial = DaotuGame.Tutorial.TutorialManager.Instance;
            if (tutorial != null)
            {
                tutorial.ReportKill();
            }

            // 通知任务进度系统（自动更新击杀类任务进度）
            var questProgress = DaotuGame.Systems.QuestProgressSystem.Instance;
            if (questProgress != null)
            {
                questProgress.OnEnemyKilled(this);
            }

            // 处理重生或销毁
            if (canRespawn)
            {
                StartCoroutine(RespawnAfterDelay());
            }
            else
            {
                Destroy(gameObject, 1f);
            }
        }

        /// <summary>
        /// 延迟重生协程
        /// </summary>
        private System.Collections.IEnumerator RespawnAfterDelay()
        {
            _isRespawning = true;

            // 等待死亡动画/效果完成
            yield return new WaitForSeconds(1f);

            // 记录位置和引用，然后隐藏敌人
            Vector3 spawnPos = _spawnPosition;
            GameObject enemyObj = gameObject;
            enemyObj.SetActive(false);

            // 在独立物体上运行剩余协程，避免被SetActive(false)终止
            GameObject coroutineHost = new GameObject("_RespawnHost");
            coroutineHost.AddComponent<RespawnHelper>().StartRespawn(respawnDelay, spawnPos, enemyObj, coroutineHost);
        }

        /// <summary>
        /// 掉落物品 - 根据掉落表生成掉落物
        /// </summary>
        protected virtual void DropLoot()
        {
            if (dropTable == null) return;

            var drops = dropTable.GenerateDrops();
            if (drops == null || drops.Count == 0) return;

            foreach (var (itemData, count) in drops)
            {
                if (itemData == null) continue;
                SpawnDropItem(itemData, count);
            }
        }

        /// <summary>
        /// 在敌人位置生成掉落物实体
        /// </summary>
        /// <param name="itemData">物品数据</param>
        /// <param name="count">数量</param>
        protected virtual void SpawnDropItem(DaotuGame.Items.ItemData itemData, int count)
        {
            // 在敌人附近随机位置生成掉落物
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 0.5f;
            Vector3 spawnPos = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

            // 创建掉落物
            GameObject dropObj = new GameObject($"DropItem_{itemData.itemName}");
            dropObj.transform.position = spawnPos;

            // 添加SpriteRenderer
            SpriteRenderer sr = dropObj.AddComponent<SpriteRenderer>();
            if (itemData.icon != null)
            {
                sr.sprite = itemData.icon;
                sr.color = itemData.GetRarityColor();
            }
            else
            {
                // 没有图标时使用默认白色方块
                Texture2D tex = new Texture2D(32, 32);
                Color[] pixels = new Color[32 * 32];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
                tex.SetPixels(pixels);
                tex.Apply();
                tex.filterMode = FilterMode.Point;
                sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
                sr.color = itemData.GetRarityColor();
            }
            sr.sortingLayerName = "Items";

            // 添加碰撞体
            CircleCollider2D col = dropObj.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;

            // 添加DropItem组件
            DaotuGame.Items.DropItem dropItem = dropObj.AddComponent<DaotuGame.Items.DropItem>();
            dropItem.Initialize(itemData, count);
        }

        public virtual void Attack(Player.PlayerStats target)
        {
            if (target != null)
            {
                target.TakeDamage(attack);
            }
        }
    }

    public enum EnemyType
    {
        Normal,     // 普通怪
        Elite,      // 精英怪
        Boss        // Boss
    }

    /// <summary>
    /// 重生辅助类 - 在独立物体上运行重生协程，避免被敌人SetActive(false)终止
    /// </summary>
    public class RespawnHelper : MonoBehaviour
    {
        public void StartRespawn(float delay, Vector3 spawnPos, GameObject enemyObj, GameObject host)
        {
            StartCoroutine(DoRespawn(delay, spawnPos, enemyObj, host));
        }

        private System.Collections.IEnumerator DoRespawn(float delay, Vector3 spawnPos, GameObject enemyObj, GameObject host)
        {
            yield return new WaitForSeconds(delay);

            // 重置状态
            enemyObj.transform.position = spawnPos;
            var eb = enemyObj.GetComponent<EnemyBase>();
            if (eb != null)
            {
                eb.currentHealth = eb.maxHealth;
                eb.isDead = false;
                eb._isRespawning = false;
            }

            // 重新激活
            enemyObj.SetActive(true);

            // 清理临时物体
            if (host != null) Destroy(host);

            Debug.Log($"{(eb != null ? eb.enemyName : "敌人")} 已重生");
        }
    }
}
