using System.Collections.Generic;
using _0_Scripts.GridGen;
using _0_Scripts.Modules;
using UnityEngine;
using UnityEngine.AI;

namespace _0_Scripts.Enemy
{
    public class EnemyAI : MonoBehaviour
    {
        public float searchInterval = 1f;
        public float attackInterval = 1.5f; // 每次攻击间隔秒数
        private float _lastAttackTime = -Mathf.Infinity; // 上次攻击时间
        private Transform _currentTarget;
        private NavMeshAgent _agent;
        private Animator _animator;
        public AudioClip bornAudioSource; // 出生音效
        public AudioClip attackAudioSource; // 攻击音效
        public GameObject bulletPrefab;
        public Transform firePoint; // 发射点

        private void Start()
        {
            InvokeRepeating(nameof(SearchForTarget), 0f, searchInterval);
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponent<Animator>();
            SoundManager.Instance.PlaySound(bornAudioSource);
        }

        void SearchForTarget()
        {
            _currentTarget = SlotManager.Instance.GetNearestBuilding(transform.position);
        }

        private void Update()
        {
            if (!_currentTarget)
            {
                SearchForTarget();
                if (!_currentTarget) return;
            }

            bool isAtDestination = (transform.position - _currentTarget.position).magnitude <= _agent.stoppingDistance;

            bool canAttack = Time.time - _lastAttackTime >= attackInterval;

            if (isAtDestination && canAttack)
            {
                _lastAttackTime = Time.time;
                _animator.SetBool("IsAttacking", true);
                _animator.SetBool("IsWalking", false);
            }
            else if (!isAtDestination)
            {
                _animator.SetBool("IsAttacking", false);
                _animator.SetBool("IsWalking", true);
            }
            else
            {
                // 攻击距离内但还在冷却 → idle
                _animator.SetBool("IsAttacking", false);
                _animator.SetBool("IsWalking", false);
            }
        }

        public void OnStartMove()
        {
            MoveTowards(_currentTarget);
        }

        void MoveTowards(Transform transform)
        {
            if (transform == null) return;
            _agent.SetDestination(transform.position);
        }

        public void OnAttackHit()
        {
            DamageCurrentTarget();
            SoundManager.Instance.PlaySound(attackAudioSource);
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }


        private void DamageCurrentTarget()
        {
            float damageRange = 2f; // 你希望伤害扩散的范围
            float frontOffset = 0.5f; // 前方偏移量

            foreach (var slot in SlotManager.Instance.GetSlotsInRange(
                         transform.position + transform.forward * frontOffset, damageRange))
            {
                slot.TakeDamage(1); // 或 slot.OnAttacked() 等
            }

            CubeUpdateManager.Instance.ProcessUpdates();
        }

        // private void OnTriggerEnter(Collider other)
        // {
        //     if (other.gameObject.layer == LayerMask.NameToLayer("Building"))
        //     {
        //         _slotsInRange.Add(other.gameObject);
        //     }
        // }
        //
        // private void OnTriggerExit(Collider other)
        // {
        //     if (other.gameObject.layer == LayerMask.NameToLayer("Building"))
        //     {
        //         _slotsInRange.Remove(other.gameObject);
        //     }
        // }
    }
}