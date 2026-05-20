using UnityEngine;
using UnityEngine.UI;
using DaotuGame.Player;

namespace DaotuGame.Tutorial
{
    /// <summary>
    /// 教程界面 - 显示教程步骤提示、高亮目标和指引箭头
    /// </summary>
    public class TutorialUI : MonoBehaviour
    {
        [Header("UI组件")]
        public Text instructionText;       // 教程提示文字
        public Image highlightImage;        // 高亮目标区域图片
        public Transform arrowTransform;    // 指引箭头

        [Header("设置")]
        public float arrowOffset = 1.5f;    // 箭头距离目标的偏移量
        public float arrowBobSpeed = 2f;    // 箭头上下浮动速度
        public float arrowBobAmount = 0.3f; // 箭头浮动幅度

        [Header("摄像机")]
        public Camera mainCamera;           // 主摄像机引用

        private bool _isVisible = false;    // 界面是否可见
        private Vector3 _arrowTargetPos;    // 箭头目标世界坐标
        private float _bobTimer = 0f;       // 浮动计时器

        protected void Awake()
        {
            // 自动获取主摄像机
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            // 初始隐藏
            Hide();
        }

        protected void Update()
        {
            if (!_isVisible) return;

            // 箭头上下浮动动画
            if (arrowTransform != null && arrowTransform.gameObject.activeSelf)
            {
                _bobTimer += Time.deltaTime * arrowBobSpeed;
                float bobOffset = Mathf.Sin(_bobTimer) * arrowBobAmount;

                // 将箭头指向目标位置的屏幕上方
                Vector3 screenPos = WorldToScreenPoint(_arrowTargetPos);
                arrowTransform.position = new Vector3(screenPos.x, screenPos.y + arrowOffset + bobOffset, screenPos.z);

                // 让箭头朝向目标
                Vector3 dir = (screenPos - arrowTransform.position).normalized;
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                arrowTransform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        /// <summary>
        /// 显示教程步骤信息
        /// </summary>
        /// <param name="step">当前教程步骤</param>
        public void ShowStep(TutorialStep step)
        {
            if (step == null) return;

            _isVisible = true;
            gameObject.SetActive(true);

            // 显示步骤提示文字
            if (instructionText != null)
            {
                instructionText.text = step.instructionText;
                instructionText.gameObject.SetActive(true);
            }

            // 根据触发类型显示不同的指引
            switch (step.triggerType)
            {
                case TutorialTriggerType.MoveToPosition:
                    // 显示目标位置的高亮和箭头
                    ShowHighlight(step.targetPosition);
                    ShowArrow(step.targetPosition);
                    break;

                case TutorialTriggerType.ApproachEnemy:
                    // 靠近敌人：箭头指向最近的敌人
                    ShowArrowToNearestEnemy();
                    HideHighlight();
                    break;

                case TutorialTriggerType.KillEnemy:
                    // 击杀任务只显示文字提示
                    HideHighlight();
                    HideArrow();
                    break;

                case TutorialTriggerType.UseSkill:
                    // 技能使用提示，箭头指向技能栏位置
                    HideHighlight();
                    HideArrow();
                    break;

                case TutorialTriggerType.AllocateAttribute:
                    // 属性分配提示
                    HideHighlight();
                    HideArrow();
                    break;

                case TutorialTriggerType.PickupItem:
                    // 拾取物品提示
                    HideHighlight();
                    HideArrow();
                    break;

                case TutorialTriggerType.EquipItem:
                    // 装备物品提示
                    HideHighlight();
                    HideArrow();
                    break;

                case TutorialTriggerType.OpenInventory:
                    // 打开背包提示
                    HideHighlight();
                    HideArrow();
                    break;
            }
        }

        /// <summary>
        /// 隐藏教程界面
        /// </summary>
        public void Hide()
        {
            _isVisible = false;

            if (instructionText != null)
            {
                instructionText.gameObject.SetActive(false);
            }

            HideHighlight();
            HideArrow();
        }

        /// <summary>
        /// 显示高亮目标区域
        /// 将高亮图片移动到目标世界位置的屏幕坐标处
        /// </summary>
        /// <param name="worldPos">目标世界坐标</param>
        public void ShowHighlight(Vector3 worldPos)
        {
            if (highlightImage == null) return;

            highlightImage.gameObject.SetActive(true);

            Vector3 screenPos = WorldToScreenPoint(worldPos);
            highlightImage.transform.position = screenPos;
        }

        /// <summary>
        /// 显示指引箭头，指向目标位置
        /// </summary>
        /// <param name="targetPos">目标世界坐标</param>
        public void ShowArrow(Vector3 targetPos)
        {
            if (arrowTransform == null) return;

            _arrowTargetPos = targetPos;
            _bobTimer = 0f;
            arrowTransform.gameObject.SetActive(true);
        }

        /// <summary>
        /// 显示箭头指向最近的敌人
        /// </summary>
        private void ShowArrowToNearestEnemy()
        {
            if (arrowTransform == null) return;

            var player = DaotuGame.Core.GameManager.Instance?.Player;
            if (player == null) return;

            var enemies = UnityEngine.Object.FindObjectsOfType<Enemy.EnemyBase>();
            if (enemies == null || enemies.Length == 0) return;

            // 找到最近的存活敌人
            float closestDistance = float.MaxValue;
            Vector3 nearestEnemyPos = Vector3.zero;
            foreach (var enemy in enemies)
            {
                if (enemy.isDead) continue;
                float dist = Vector3.Distance(player.transform.position, enemy.transform.position);
                if (dist < closestDistance)
                {
                    closestDistance = dist;
                    nearestEnemyPos = enemy.transform.position;
                }
            }

            if (closestDistance < float.MaxValue)
            {
                ShowArrow(nearestEnemyPos);
            }
        }

        /// <summary>
        /// 隐藏高亮
        /// </summary>
        private void HideHighlight()
        {
            if (highlightImage != null)
            {
                highlightImage.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 隐藏箭头
        /// </summary>
        private void HideArrow()
        {
            if (arrowTransform != null)
            {
                arrowTransform.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 世界坐标转屏幕坐标
        /// </summary>
        /// <param name="worldPos">世界坐标</param>
        /// <returns>屏幕坐标</returns>
        private Vector3 WorldToScreenPoint(Vector3 worldPos)
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            return mainCamera != null ? mainCamera.WorldToScreenPoint(worldPos) : Vector3.zero;
        }
    }
}
