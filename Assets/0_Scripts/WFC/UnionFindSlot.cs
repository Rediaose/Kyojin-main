using System;
using System.Collections.Generic;
using System.Linq;
using _0_Scripts.Modules;

namespace _0_Scripts.WFC
{
    public class UnionFindSlot
    {
        private Dictionary<Slot, Slot> _parent = new();
        private HashSet<Slot> _validSlotSet; // 所有合法 Slot
        private Dictionary<Slot, int> _count = new(); // 每个集合中合法 Slot 的数量
        private HashSet<Slot> _invalidRoots = new(); // 含有非法 Slot 的集合根
        
        private Dictionary<String,int> _gardenArea = new Dictionary<String, int>
        {
            { "11101111", 1 },
            { "11001111", 2 },
            { "00011111", 3 },
            { "00001111", 4 }
        };

        public Dictionary<Slot, int> Count => _count;

        public UnionFindSlot(List<Slot> validSlots)
        {
            _validSlotSet = new HashSet<Slot>(validSlots);
            foreach (var slot in validSlots)
            {
                _parent[slot] = slot;
                _count[slot] = _gardenArea[slot.ALLPossibleModules[0].Mesh.name.Substring(0,8)];
            }
        }

        private void Ensure(Slot x)
        {
            if (!_parent.ContainsKey(x))
            {
                _parent[x] = x;
                // 如果不是合法 slot，直接标记为非法集合
                if (!_validSlotSet.Contains(x))
                {
                    _invalidRoots.Add(x);
                    _count[x] = 0; // 非法 Slot 不贡献合法计数
                }
            }
        }

        public Slot Find(Slot x)
        {
            Ensure(x);
            if (_parent[x] != x)
            {
                _parent[x] = Find(_parent[x]);
            }

            return _parent[x];
        }

        public void Union(Slot a, Slot b)
        {
            Slot rootA = Find(a);
            Slot rootB = Find(b);

            if (rootA == rootB) return;

            // 合并时判断是否涉及非法 Slot
            bool isInvalid = _invalidRoots.Contains(rootA) || _invalidRoots.Contains(rootB);

            // 简单合并 rootB 到 rootA
            _parent[rootB] = rootA;

            // 合并合法数量
            _count[rootA] = _count.GetValueOrDefault(rootA, 0) + _count.GetValueOrDefault(rootB, 0);
            _count.Remove(rootB);

            if (isInvalid)
            {
                _invalidRoots.Add(rootA);
            }
        }

        // 判断一个集合是否有效（无非法 slot）
        public bool IsValidSet(Slot x)
        {
            Slot root = Find(x);
            return !_invalidRoots.Contains(root);
        }

        // 获取所有有效集合的合法Slot数量
        public (Dictionary<Slot, int>, Dictionary<Slot, int>) GetSetSizes()
        {
            var validResult = new Dictionary<Slot, int>();
            var invalidResult = new Dictionary<Slot, int>();
            foreach (var kvp in _count)
            {
                var root = kvp.Key;
                if (_invalidRoots.Contains(root))
                {
                    invalidResult[root] = kvp.Value;
                }
                else
                {
                    validResult[root] = kvp.Value;
                }
            }

            return (validResult,invalidResult);
        }

        public Dictionary<Slot, int> GetGardenSlots()
        {
            var res = new Dictionary<Slot, int>();
            
            foreach (var kvp in _parent.ToArray())
            {
                var root = Find(kvp.Key);
                if (_invalidRoots.Contains(root)) continue;
                res[kvp.Key] = _count[root];
            }

            return res;
        }
    }
}