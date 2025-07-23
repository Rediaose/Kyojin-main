using System;
using System.Collections.Generic;
using System.Linq;
using ColliderSys;
using GridGen;
using Modules;
using UnityEngine;
using Grid = GridGen.Grid;

namespace WFC
{
    public class WaveFunctionCollapse : MonoBehaviour
    {
        private WorldMaster worldMaster;
        private GridGenerator gridGenerator;
        private ModuleLibrary moduleLibrary;

        public static List<Slot> resetSlots = new List<Slot>();
        public HashSet<Slot> InvolvedSlots = new HashSet<Slot>();

        private void Awake()
        {
            worldMaster = GetComponentInParent<WorldMaster>();
            gridGenerator = worldMaster.gridGen;
            moduleLibrary = Instantiate(gridGenerator.moduleLibrary);
        }

        public void WFC()
        {
            Reset();
            UpdateModule();
        }

        private void Reset()
        {
            while (resetSlots.Count > 0)
            {
                Slot slot = resetSlots[0];
                resetSlots.RemoveAt(0);
                var neighborCubes = slot.SubQuadCube.NeighborCubes;
                foreach (var neighborCube in neighborCubes)
                {
                    if (neighborCube != null && neighborCube.IsActive() && !neighborCube.Slot.shouldReset)
                    {
                        neighborCube.Slot.ReSetPossibleModules();
                        resetSlots.Add(neighborCube.Slot);
                        Debug.Log("重置");
                    }
                }
            }
        }

        private void CollapseAndPropagate()
        {
        }

        private void UpdateModule()
        {
            foreach (var slot in InvolvedSlots)
            {
                slot.UpdateModule(slot.PossibleModules[slot.selectedIndex]);
            }

            InvolvedSlots.Clear();
        }
    }
}