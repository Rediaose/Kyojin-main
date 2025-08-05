using UnityEngine;

namespace _0_Scripts.Minion
{
    public class ArcherFire : FireBase
    {
        protected override bool Fire()
        {
            Transform target = GetNearestTarget();
            if (!target) return false;

            Debug.Log($"{transform.name}在{Time.time}开火");
            return true;
        }
    }
}
