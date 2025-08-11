using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _0_Scripts.MapInitializeSys;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _0_Scripts.Enemy
{
    public class EnemyGenerator : MonoBehaviour
    {
        public GameObject enemyPrefab;      // 要生成的敌人
        public Transform center;            // 圆心（不设就用世界原点）
        public float radius;          // 半径
        public float minInterval = 1f;      // 最小间隔
        public float maxInterval = 2f;      // 最大间隔
        private float baseInterval = 15f;

        void Start()
        {
            if (center == null) center = transform; // 默认以自身为圆心
            radius = WallInitializeSystem.Instance.radius + 5;
            StartCoroutine(SpawnLoop());
        }

        IEnumerator SpawnLoop()
        {
            while (true)
            {
                var interval = baseInterval - Time.timeSinceLevelLoad / 30;
                if(interval<0.2*baseInterval) interval = 0.2f*baseInterval;
                yield return new WaitForSeconds(Random.Range(minInterval*interval, maxInterval*interval));

                // 随机一个角度
                float angle = Random.Range(0, 360);
                float rad = angle * Mathf.Deg2Rad;

                // 计算位置
                Vector3 pos = center.position + new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * radius;
                pos.y = 0.6f; // 固定高度

                // 生成敌人
                Instantiate(enemyPrefab, pos, Quaternion.identity);
            }
        }

        
    }
}