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
        public GameObject enemyPrefab;
        public Transform center;
        public float radius;
        public float minInterval = 1f;
        public float maxInterval = 2f;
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
                
                float angle = Random.Range(0, 360);
                float rad = angle * Mathf.Deg2Rad;
                
                Vector3 pos = center.position + new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * radius;
                pos.y = 0.6f;
                
                Instantiate(enemyPrefab, pos, Quaternion.identity);
            }
        }

        
    }
}