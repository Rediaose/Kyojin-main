using System;
using System.Collections.Generic;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.UI;
using UnityEngine;

namespace _0_Scripts.Modules
{
    public class SlotManager : SingletonMono<SlotManager>
    {
        private HashSet<Slot> _slots = new HashSet<Slot>();
        
        public void Register(Slot slot) => _slots.Add(slot);
        public void Unregister(Slot slot) => _slots.Remove(slot);

        private void Update()
        {
            if(Time.timeSinceLevelLoad< 3f) return;
            if(_slots.Count==0) GameOverUI.Instance.ShowGameOver(false);
        }

        public Transform GetNearestBuilding(Vector3 pos)
        {
            _slots.RemoveWhere(s => s == null);
            
            Transform nearest = null;
            float minDist = float.MaxValue;
            foreach (var s in _slots)
            {
                if (!s) continue;
                float dist = Vector3.SqrMagnitude(s.transform.position - pos);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = s.transform;
                }
            }
            return nearest;
        }
        
        public IEnumerable<Slot> GetSlotsInRange(Vector3 center, float range)
        {
            float sqrRange = range * range;
            foreach (var subQuad in GridGenerator.Instance.GetGrid().SubQuads)
            {
                if ((subQuad.GetCenterPosition() - center).sqrMagnitude < sqrRange)
                {
                    foreach (var subQuadCube in subQuad.SubQuadCubes)
                    {
                        if (subQuadCube.Slot != null)
                        {
                            yield return subQuadCube.Slot;
                        }
                    }
                }
            }
        }
    }
}