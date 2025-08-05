using _0_Scripts.Modules;
using UnityEngine;

namespace _0_Scripts.Enemy
{
    public class EnemyAI : MonoBehaviour
    {
        public float searchInterval = 1f;
        public float attackDistance = 2f;
        public float moveSpeed = 3f;
        private Transform _currentTarget;

        private void Start()
        {
            InvokeRepeating(nameof(SearchForTarget), 0f, searchInterval);
        }

        void SearchForTarget()
        {
            _currentTarget = SlotManager.Instance.GetNearestBuilding(transform.position);
        }

        private void Update()
        {
            // 如果当前目标不存在（被拆除了等），立即重新找目标
            if (!_currentTarget)
            {
                SearchForTarget();
                if (!_currentTarget) return;
            }

            float dist = Vector3.Distance(transform.position, _currentTarget.position);
            if (dist > attackDistance)
            {
                MoveTowards(_currentTarget.position);
            }
            else
            {
                Attack();
            }
        }

        void MoveTowards(Vector3 targetPos)
        {
            // 你的移动逻辑，例如 NavMesh 或自定义移动
            Vector3 dir = (targetPos - transform.position).normalized;
            transform.position += dir * (moveSpeed * Time.deltaTime);

            // 朝向目标（可选）
            if (dir != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(dir);
            }
        }

        void Attack()
        {
            // 攻击逻辑
            Debug.Log("发起攻击");
        }
    }
}