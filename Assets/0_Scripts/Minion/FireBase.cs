using System;
using System.Collections.Generic;
using UnityEngine;

namespace _0_Scripts.Minion
{
    public abstract class FireBase : MonoBehaviour
    {
        public List<Transform> targetsInRange = new List<Transform>();
        public float cooldownTime = 1.0f; // 触发间隔时间
        protected float cooldownTimer = 0; // 触发间隔时间

        private void Awake()
        {
            // Debug.Log($"{transform.name}于{Time.time}被生成");
        }

        //Minion只会和敌人发生Trigger 所以只要发生就可以直接将其加入目标列表
        protected virtual void OnTriggerEnter(Collider other)
        {
            targetsInRange.Add(other.transform);
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            targetsInRange.Remove(other.transform);
        }

        private void Update()
        {
            // 更新冷却计时器
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
            }

            // 检查是否可以触发攻击
            if (cooldownTimer <= 0)
            {
                if (Fire())
                {
                    cooldownTimer = cooldownTime; // 重置冷却计时器
                }
            }
        }

        protected abstract bool Fire();

        public Transform GetNearestTarget()
        {
            Transform nearest = null;
            float minDist = float.MaxValue;
            targetsInRange.RemoveAll(t=> t == null); // 清理空引用
            foreach (var target in targetsInRange)
            {
                if (!target) continue;
                float dist = Vector3.Distance(transform.position, target.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = target;
                }
            }

            return nearest;
        }
    }
}