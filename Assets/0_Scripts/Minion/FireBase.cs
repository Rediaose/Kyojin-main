using System;
using System.Collections.Generic;
using _0_Scripts.Enemy;
using _0_Scripts.GridGen;
using _0_Scripts.Modules;
using UnityEngine;

namespace _0_Scripts.Minion
{
    public class FireBase : MonoBehaviour
    {
        public List<Transform> targetsInRange = new List<Transform>();
        public float cooldownTime = 2.0f; 
        protected float cooldownTimer = 0;
        public SubQuadCube subQuadCube;
        public int baseDamage = 10;
        public Transform trans;
        public AudioClip attackSound;
        public GameObject bulletPrefab;
        public Transform firePoint;

        private Animator _animator;
        private Transform _currentTarget;

        public float turnSpeed = 5f; // 转向速度

        private void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                targetsInRange.Add(other.transform);
        }

        protected virtual void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                targetsInRange.Remove(other.transform);
        }

        private void Update()
        {
            // 更新冷却计时器
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
            }

            // 获取最近的目标
            _currentTarget = GetNearestTarget();

            if (_currentTarget != null)
            {
                _animator.SetBool("IsAiming", true);
            }
            else
            {
                _animator.SetBool("IsAiming", false);
                return;
            }

            if (TurnTowardsTarget(_currentTarget) && cooldownTimer <= 0)
            {
                _animator.SetTrigger("Attack");
            }
        }

        // 转向敌人
        protected bool TurnTowardsTarget(Transform target)
        {
            if (target == null) return false;

            Vector3 direction = target.position - trans.position;
            direction.y = 0; // 保证只绕 Y 轴旋转

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            trans.rotation =
                Quaternion.Slerp(trans.rotation, targetRotation, Time.deltaTime * turnSpeed); // 转向速度

            // 判断是否已经接近目标方向
            return Quaternion.Angle(trans.rotation, targetRotation) < 5f; // 转向角度小于 5 度就认为完成
        }

        // 获取最近的目标
        public Transform GetNearestTarget()
        {
            Transform nearest = null;
            float minDist = float.MaxValue;
            targetsInRange.RemoveAll(t => t == null); // 清理空引用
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
        
        public void OnAttackHit()
        {
            DamageCurrentTarget();
            if (_currentTarget == null) return;
            var neckTrans = _currentTarget.GetComponent<EnemyHealth>().neck;
            var direction = Quaternion.LookRotation(neckTrans.position - firePoint.position);
            Instantiate(bulletPrefab, firePoint.position, direction);
            SoundManager.Instance.PlaySound(attackSound);
        }

        private void DamageCurrentTarget()
        {
            cooldownTimer = cooldownTime; // 重置冷却计时器

            var dmg = baseDamage * (1 + 0.5f * subQuadCube.Y) * (Mathf.Sqrt(subQuadCube.population) * 0.5f + 1);

            if (_currentTarget != null)
            {
                var enemyHealth = _currentTarget.GetComponent<Enemy.EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage((int)dmg);
                }
            }
        }
    }
}