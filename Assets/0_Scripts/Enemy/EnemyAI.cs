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

        private readonly HashSet<GameObject> _slotsInRange = new HashSet<GameObject>();

        private void Start()
        {
            InvokeRepeating(nameof(SearchForTarget), 0f, searchInterval);
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponent<Animator>();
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

            _slotsInRange.RemoveWhere(s=> s == null); // 清理空引用
            bool isAttacking = _slotsInRange.Count > 0;
            bool canAttack = Time.time - _lastAttackTime >= attackInterval;

            if (isAttacking && canAttack)
            {
                _lastAttackTime = Time.time;
                _animator.SetBool("IsAttacking", true);
                _animator.SetBool("IsWalking", false);
                Attack();
            }
            else if (!isAttacking)
            {
                _animator.SetBool("IsAttacking", false);
                _animator.SetBool("IsWalking", true);
                MoveTowards(_currentTarget.position);
            }
            else
            {
                // 攻击距离内但还在冷却 → idle
                _animator.SetBool("IsAttacking", false);
                _animator.SetBool("IsWalking", false);
            }
        }


        void MoveTowards(Vector3 targetPos)
        {
            _agent.SetDestination(targetPos);
        }

        void Attack()
        {
            // 造成破坏逻辑（例如对建筑造成伤害）
            DamageCurrentTarget();
        }

        private void DamageCurrentTarget()
        {
            float damageRange = 1.5f; // 你希望伤害扩散的范围
            float frontOffset = 0.5f; // 前方偏移量

            foreach (var slot in SlotManager.Instance.GetSlotsInRange(
                         transform.position + transform.forward * frontOffset, damageRange))
            {
                slot.TakeDamage(1); // 或 slot.OnAttacked() 等
            }

            CubeUpdateManager.Instance.ProcessUpdates();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("SlotCollider"))
            {
                _slotsInRange.Add(other.gameObject);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("SlotCollider"))
            {
                _slotsInRange.Remove(other.gameObject);
            }
        }
    }
}