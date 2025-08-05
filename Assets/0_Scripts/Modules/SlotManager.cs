using System.Collections.Generic;
using _0_Scripts.BaseClass;
using UnityEngine;

namespace _0_Scripts.Modules
{
    public class SlotManager : SingletonMono<SlotManager>
    {
        private HashSet<Transform> _slots = new HashSet<Transform>();
        
        public void Register(Transform slot) => _slots.Add(slot);
        public void Unregister(Transform slot) => _slots.Remove(slot);

        public Transform GetNearestBuilding(Vector3 pos)
        {
            _slots.RemoveWhere(s => s == null);
            
            Transform nearest = null;
            float minDist = float.MaxValue;
            foreach (var s in _slots)
            {
                if (!s) continue;
                float dist = Vector3.SqrMagnitude(s.position - pos);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = s;
                }
            }
            return nearest;
        }
    }
}