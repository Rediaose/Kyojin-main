using System;
using UnityEngine;

namespace _0_Scripts.Minion
{
    public class CannonFire : FireBase
    {
        protected override bool Fire()
        {
            Transform target = GetNearestTarget();
            if (!target) return false;

            Debug.Log($"{transform.name}在{Time.time}开火");
            return true;

            // // 计算炮弹的发射方向
            // Vector3 direction = (target.position - transform.position).normalized;
            //
            // // 创建炮弹实例
            // GameObject cannonball = Instantiate(Resources.Load<GameObject>("CannonballPrefab"), transform.position, Quaternion.identity);
            // cannonball.transform.forward = direction; // 设置炮弹的朝向
            //
            // // 添加刚体和力
            // Rigidbody rb = cannonball.GetComponent<Rigidbody>();
            // if (rb != null)
            // {
            //     rb.AddForce(direction * 500f); // 调整力的大小以适应游戏需求
            // }
        }
    }
}