using UnityEngine;

namespace _0_Scripts.Enemy
{
    public class ProjectileBoomer : MonoBehaviour
    {
        public float hitOffset = 0f;
        public bool UseFirePointRotation;
        public Vector3 rotationOffset = new Vector3(0, 0, 0);
        public GameObject hit;
        public GameObject flash;
        public GameObject[] Detached;

        void Start()
        {
            if (flash != null)
            {
                var flashInstance = Instantiate(flash, transform.position, Quaternion.identity);
                flashInstance.transform.forward = gameObject.transform.forward;
                var flashPs = flashInstance.GetComponent<ParticleSystem>();
                if (flashPs != null)
                {
                    Destroy(flashInstance, flashPs.main.duration);
                }
                else
                {
                    var flashPsParts = flashInstance.transform.GetChild(0).GetComponent<ParticleSystem>();
                    Destroy(flashInstance, flashPsParts.main.duration);
                }
            }

            if (hit != null)
            {
                var hitInstance = Instantiate(hit, transform.position, Quaternion.identity);

                var hitPs = hitInstance.GetComponent<ParticleSystem>();
                if (hitPs != null)
                {
                    Destroy(hitInstance, hitPs.main.duration);
                }
                else
                {
                    var hitPsParts = hitInstance.transform.GetChild(0).GetComponent<ParticleSystem>();
                    Destroy(hitInstance, hitPsParts.main.duration);
                }
            }
            foreach (var detachedPrefab in Detached)
            {
                if (detachedPrefab != null)
                {
                    detachedPrefab.transform.parent = null;
                }
            }
            Destroy(gameObject);
        }
    }
}
