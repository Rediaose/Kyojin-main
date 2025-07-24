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

        //不能改成优先级队列 因为在遍历时每个Slot的可能性会发生变化
        public List<Slot> needCollapseSlots = new List<Slot>();

        private Stack<Slot> PropageteStack = new Stack<Slot>();

        private void Awake()
        {
            worldMaster = GetComponentInParent<WorldMaster>();
            gridGenerator = worldMaster.gridGen;
            moduleLibrary = Instantiate(gridGenerator.moduleLibrary);
        }

        public void WFC()
        {
            Reset();
            CollapseAndPropagate();
            UpdateModule();
        }

        private void Reset()
        {
            Debug.Log(resetSlots.Count);
            while (resetSlots.Count > 0)
            {
                Slot slot = resetSlots[0];
                resetSlots.RemoveAt(0);
                if (!needCollapseSlots.Contains(slot))
                {
                    needCollapseSlots.Add(slot);
                }

                var neighborCubes = slot.SubQuadCube.NeighborCubes;
                foreach (var neighborCube in neighborCubes)
                {
                    if (neighborCube != null && neighborCube.IsActive() && neighborCube.Slot.shouldReset)
                    {
                        neighborCube.Slot.ReSetPossibleModules();
                        Debug.Log("重置");
                    }
                }
            }
        }

        private void CollapseAndPropagate()
        {
            while (needCollapseSlots.Count > 0)
            {
                var collapsingSlot = GetCollapsingSlot();
                Collapse(collapsingSlot);
                Propagate(collapsingSlot);
            }
        }

        private Slot GetCollapsingSlot()
        {
            var minPossibleCount = int.MaxValue;
            Slot collapsingSlot = null;

            foreach (var slot in needCollapseSlots)
            {
                if (slot.realPossibleIndices.Count < minPossibleCount)
                {
                    minPossibleCount = slot.realPossibleIndices.Count;
                    collapsingSlot = slot;
                }
            }

            return collapsingSlot;
        }

        private void Collapse(Slot collapsingSlot)
        {
            needCollapseSlots.Remove(collapsingSlot);
            if (!collapsingSlot) return;
            collapsingSlot.Collapse();
            Debug.Log(collapsingSlot.name + "坍缩为 " + collapsingSlot.realPossibleIndices[0]);
            
        }

        private void Constrain(Slot neighborSlot, HashSet<String> possibleSockets, int dirNgb2Curr)
        {
            var countBefore = neighborSlot.realPossibleIndices.Count;
            neighborSlot.realPossibleIndices.RemoveAll(possibleIndex =>
            {
                var possibleModule = neighborSlot.ALLPossibleModules[possibleIndex];
                return !possibleSockets
                    .Contains(possibleModule.Sockets[dirNgb2Curr]);
            });
            if (neighborSlot.realPossibleIndices.Count == 0)
            {
                Debug.LogError("邻居Slot " + neighborSlot.name +"约束前有"+countBefore+ "种可能性，约束后可能性被约束到0了，将保留默认的0下标模块");
                neighborSlot.realPossibleIndices.Add(0);
            }

            if (countBefore != neighborSlot.realPossibleIndices.Count)
            {
                PropageteStack.Push(neighborSlot);
            }
        }

        private void Propagate(Slot collapsingSlot)
        {
            PropageteStack.Push(collapsingSlot);
            while (PropageteStack.Count > 0)
            {
                var currPropagateSlot = PropageteStack.Pop();
                var possibleSocketsAllDirs = currPropagateSlot.GetPossibleSockets();
                for (int dirCurr2Ngb = 0; dirCurr2Ngb < 6; dirCurr2Ngb++)
                {
                    if (currPropagateSlot.SubQuadCube.NeighborCubes[dirCurr2Ngb] == null ||
                        !currPropagateSlot.SubQuadCube.NeighborCubes[dirCurr2Ngb].Slot) continue;
                    var neighborSlot = currPropagateSlot.SubQuadCube.NeighborCubes[dirCurr2Ngb].Slot;
                    var possibleSockets = possibleSocketsAllDirs[dirCurr2Ngb];
                    var dirNgb2Curr = neighborSlot.SubQuadCube.NeighborCubes.IndexOf(currPropagateSlot.SubQuadCube);
                    Constrain(neighborSlot, possibleSockets, dirNgb2Curr);
                }
            }
        }

        private void UpdateModule()
        {
            foreach (var slot in GridGenerator.slots)
            {
                slot.UpdateModule(slot.ALLPossibleModules[slot.realPossibleIndices[0]]);
            }
        }
    }
}