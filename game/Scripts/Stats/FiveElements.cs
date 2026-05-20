using UnityEngine;

namespace DaotuGame.Player
{
    /// <summary>
    /// 五行属性枚举
    /// </summary>
    public enum FiveElement
    {
        Metal,  // 金 - 物理攻击
        Wood,   // 木 - 控制
        Water,  // 水 - 治疗
        Fire,   // 火 - 法术攻击
        Earth   // 土 - 防御
    }

    /// <summary>
    /// 五行属性数据
    /// </summary>
    [System.Serializable]
    public struct FiveElementStats
    {
        public int metal;
        public int wood;
        public int water;
        public int fire;
        public int earth;

        public int Get(FiveElement element)
        {
            return element switch
            {
                FiveElement.Metal => metal,
                FiveElement.Wood => wood,
                FiveElement.Water => water,
                FiveElement.Fire => fire,
                FiveElement.Earth => earth,
                _ => 0
            };
        }

        public void Set(FiveElement element, int value)
        {
            switch (element)
            {
                case FiveElement.Metal: metal = value; break;
                case FiveElement.Wood: wood = value; break;
                case FiveElement.Water: water = value; break;
                case FiveElement.Fire: fire = value; break;
                case FiveElement.Earth: earth = value; break;
            }
        }

        public void Add(FiveElement element, int amount)
        {
            Set(element, Get(element) + amount);
        }

        public int Total()
        {
            return metal + wood + water + fire + earth;
        }

        public bool AllAbove(int threshold)
        {
            return metal >= threshold && wood >= threshold && water >= threshold 
                   && fire >= threshold && earth >= threshold;
        }
    }
}
