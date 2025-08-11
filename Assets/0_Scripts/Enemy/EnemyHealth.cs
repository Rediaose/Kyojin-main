using System;
using UnityEngine;

namespace _0_Scripts.Enemy
{
    public class EnemyHealth : MonoBehaviour
    {
        public float hp = 100;
        public Animator animator;
        public AudioClip deathSound;
        public Transform neck;
        bool isDying = false;

        private void Awake()
        {
            hp = 500 * (1f + Time.timeSinceLevelLoad / 600f);
            if(hp>=1000) hp = 1000;
        }

        public void TakeDamage(int damage)
        {
            hp -= damage;
            if (hp <= 0 && !isDying)
            {
                Die();
            }
        }

        private void Die()
        {
            animator.SetTrigger("StartDying");
            isDying = true;
            SoundManager.Instance.PlaySound(deathSound);
        }

        public void OnDyingEnd()
        {
            Destroy(gameObject);
        }
    }
}