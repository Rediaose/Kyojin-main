using System.Collections.Generic;
using _0_Scripts.BaseClass;
using UnityEngine;

namespace _0_Scripts.Modules
{
    public class SlotPool : SingletonMono<SlotPool>
    {
        [SerializeField] private GameObject slotPrefab;
        private readonly Queue<Slot> _pool = new();

        public Slot GetSlot()
        {
            Slot slot;
            if (_pool.Count > 0)
            {
                slot = _pool.Dequeue();
                slot.gameObject.SetActive(true);
            }
            else
            {
                slot = Instantiate(slotPrefab, transform).GetComponent<Slot>();
            }

            return slot;
        }

        public void ReturnToPool(Slot slot)
        {
            slot.ResetForPool();
            _pool.Enqueue(slot);
        }

    }
}