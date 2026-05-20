using UnityEngine;

namespace DaotuGame.NPC
{
    /// <summary>
    /// NPC工厂 - 静态类，根据类型创建不同的NPC
    /// 统一NPC创建流程，确保所有NPC都有正确的组件和外观
    /// </summary>
    public static class NPCFactory
    {
        /// <summary>
        /// 创建NPC
        /// </summary>
        /// <param name="name">NPC名字</param>
        /// <param name="type">NPC类型</param>
        /// <param name="position">生成位置</param>
        /// <returns>创建的NPC GameObject</returns>
        public static GameObject CreateNPC(string name, NPCType type, Vector3 position)
        {
            // 创建NPC根物体
            GameObject npcObj = new GameObject($"NPC_{name}");
            npcObj.transform.position = position;

            // 设置NPC缩放为1.5倍，使其更大更醒目
            npcObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

            // 创建Sprite纹理（1x1世界单位）
            Texture2D tex = new Texture2D(100, 100);
            Color[] pixels = new Color[100 * 100];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 100, 100), new Vector2(0.5f, 0.5f), 100f);

            // 添加SpriteRenderer作为NPC本体
            SpriteRenderer spriteRenderer = npcObj.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = NPCBase.GetTypeColor(type);
            spriteRenderer.sortingLayerName = "Default";
            spriteRenderer.sortingOrder = 1;

            // 添加Collider用于物理检测
            BoxCollider2D collider = npcObj.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1f, 1.2f);
            collider.isTrigger = true;

            // 根据类型添加对应的NPC脚本
            switch (type)
            {
                case NPCType.Quest:
                    QuestNPC questNPC = npcObj.AddComponent<QuestNPC>();
                    questNPC.npcName = name;
                    questNPC.npcType = type;
                    questNPC.spriteColor = NPCBase.GetTypeColor(type);
                    break;

                case NPCType.Shop:
                    // ShopNPC暂未实现，使用NPCBase
                    NPCBase shopNPC = npcObj.AddComponent<NPCBase>();
                    shopNPC.npcName = name;
                    shopNPC.npcType = type;
                    shopNPC.spriteColor = NPCBase.GetTypeColor(type);
                    Debug.Log($"商店NPC「{name}」已创建（商店功能待实现）");
                    break;

                case NPCType.Heal:
                    HealNPC healNPC = npcObj.AddComponent<HealNPC>();
                    healNPC.npcName = name;
                    healNPC.npcType = type;
                    healNPC.spriteColor = NPCBase.GetTypeColor(type);
                    break;

                case NPCType.Lore:
                    NPCBase loreNPC = npcObj.AddComponent<NPCBase>();
                    loreNPC.npcName = name;
                    loreNPC.npcType = type;
                    loreNPC.spriteColor = NPCBase.GetTypeColor(type);
                    break;

                case NPCType.Blacksmith:
                    // BlacksmithNPC暂未实现，使用NPCBase
                    NPCBase blacksmithNPC = npcObj.AddComponent<NPCBase>();
                    blacksmithNPC.npcName = name;
                    blacksmithNPC.npcType = type;
                    blacksmithNPC.spriteColor = NPCBase.GetTypeColor(type);
                    Debug.Log($"铁匠NPC「{name}」已创建（铁匠功能待实现）");
                    break;

                default:
                    NPCBase defaultNPC = npcObj.AddComponent<NPCBase>();
                    defaultNPC.npcName = name;
                    defaultNPC.npcType = type;
                    defaultNPC.spriteColor = NPCBase.GetTypeColor(type);
                    break;
            }

            Debug.Log($"创建NPC: {name} (类型: {type}) 位置: {position} 最终位置: {npcObj.transform.position}");
            return npcObj;
        }

        /// <summary>
        /// 创建NPC并指定父物体
        /// </summary>
        /// <param name="name">NPC名字</param>
        /// <param name="type">NPC类型</param>
        /// <param name="position">生成位置</param>
        /// <param name="parent">父物体</param>
        /// <returns>创建的NPC GameObject</returns>
        public static GameObject CreateNPC(string name, NPCType type, Vector3 position, Transform parent)
        {
            GameObject npcObj = CreateNPC(name, type, position);
            if (parent != null)
            {
                npcObj.transform.SetParent(parent);
                npcObj.transform.localPosition = position;
            }
            Debug.Log($"NPC「{name}」设置父物体后 - worldPosition: {npcObj.transform.position}, localPosition: {npcObj.transform.localPosition}");
            return npcObj;
        }
    }
}
