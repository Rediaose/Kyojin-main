using System;
using System.Collections.Generic;
using System.Linq;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.Modules;
using _0_Scripts.ProductionSys;
using UnityEngine;

namespace _0_Scripts.WFC
{
    public class PostWFCSystem : SingletonMono<PostWFCSystem>
    {
        private Dictionary<Slot, int> _gardenSlots = new Dictionary<Slot, int>();

        private static Dictionary<String, int> _roofTopArea = new Dictionary<String, int>
        {
            { "00001000", 1 },
            { "00001100", 2 },
            { "00001110", 3 },
            { "00001111", 4 }
        };

        public void PostProcess()
        {
            GenerateGarden();
            GetRoofTopsProduction();
        }

        private void GenerateGarden()
        {
            var validSlots = GridGenerator.Instance.GetGrid().PossibleGardens.ToList();
            var uf = new UnionFindSlot(validSlots);

            foreach (var slot in validSlots)
            {
                foreach (var neighbor in GetValidNeighbors(slot))
                {
                    uf.Union(slot, neighbor); // 即使 neighbor 不在 validSlots 中也没关系
                }
            }

            // 获取所有有效集合的大小
            var (validSizes, invalidSizes) = uf.GetSetSizes();

            foreach (var kvp in validSizes)
            {
                var slot = kvp.Key;
                // Debug.Log($"有效集合根节点：{kvp.Key.name} 有效集合大小：{kvp.Value}");
                slot.UpdateModule(GridGenerator.Instance.gardenLibrary.GetModules(slot.SubQuadCube.Bit)[0]);
            }

            foreach (var kvp in invalidSizes)
            {
                // Debug.Log($"无效集合根节点：{kvp.Key.name} 无效集合大小：{kvp.Value}");
            }

            var currGardenSlots = uf.GetGardenSlots();
            foreach (var (slot, _) in currGardenSlots)
            {
                var module = GridGenerator.Instance.gardenLibrary.GetModules(slot.SubQuadCube.Bit)[0];
                if (slot.materials != module.materials)
                    slot.UpdateModule(module);
            }

            //对新增的花园模块进行处理
            foreach (var slot in currGardenSlots.Keys.Except(_gardenSlots.Keys))
            {
                slot.SubQuadCube.NeighborCubes[4].population += currGardenSlots[slot];
            }

            //对移除的花园模块进行处理
            foreach (var (slot, oldSize) in _gardenSlots.Except(currGardenSlots))
            {
                slot.SubQuadCube.NeighborCubes[4].population -= oldSize;
                if (currGardenSlots.TryGetValue(slot, out int newSize))
                    slot.SubQuadCube.NeighborCubes[4].population += newSize;
            }

            _gardenSlots = currGardenSlots;
        }

        private void GetRoofTopsProduction()
        {
            // 获取屋顶的生产值
            var grid = GridGenerator.Instance.GetGrid();
            ProductionManager.Instance.productionRate = 0;
            foreach (var roofTop in grid.RoofTops)
            {
                var roofTopArea = GetArea(roofTop);
                ProductionManager.Instance.productionRate += (0.1f + 0.05f * roofTop.SubQuadCube.Y) *
                    (Mathf.Sqrt(roofTop.SubQuadCube.population) *
                        0.5f + 1) * roofTopArea / 4 * 10;
            }
        }

        private List<Slot> GetValidNeighbors(Slot slot)
        {
            var module = slot.ALLPossibleModules[0];
            var indices = new List<int>();
            if (module.Mesh.name.Substring(0, 8) == "00001111" || module.Mesh.name.Substring(0, 8) == "00011111")
            {
                indices = new List<int> { 0, 1, 2, 3 };
            }
            else if (module.Mesh.name.Substring(0, 8) == "11001111")
            {
                indices = new List<int> { 1, 2, 3 };
            }
            else if (module.Mesh.name.Substring(0, 8) == "11101111")
            {
                indices = new List<int> { 2, 3 };
            }

            for (int i = 0; i < indices.Count; i++)
            {
                indices[i] = (indices[i] + module.Rotation) % 4;
            }

            var result = new List<Slot>();
            foreach (var index in indices)
            {
                if (slot.SubQuadCube.NeighborCubes[index].Slot)
                    result.Add(slot.SubQuadCube.NeighborCubes[index].Slot);
            }

            return result;
        }

        public int GetArea(Slot slot)
        {
            return _roofTopArea[slot.ALLPossibleModules[0].Mesh.name.Substring(0, 8)];
        }
    }
}