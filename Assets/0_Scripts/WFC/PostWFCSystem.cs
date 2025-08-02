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
        public void PostProcess()
        {
            // GenerateGarden();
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

            // 获取所有有效集合的大小（只包含合法 slot）
            List<int> validSizes = uf.GetValidSetSizes();

            foreach (var kvp in uf.Count)
            {
                Debug.Log($"有效集合根节点：{kvp.Key.name} 有效集合大小：{kvp.Value}");
            }
        }

        private void GetRoofTopsProduction()
        {
            // 获取屋顶的生产值
            var grid = GridGenerator.Instance.GetGrid();
            ProductionManager.Instance.productionRate = 0;
            foreach (var roofTop in grid.RoofTops)
            {
                ProductionManager.Instance.productionRate += 0.1f + 0.05f * roofTop.SubQuadCube.Y;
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
                if(slot.SubQuadCube.NeighborCubes[index].Slot)
                    result.Add(slot);
            }

            return result;
        }
    }
}