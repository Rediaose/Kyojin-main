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
        public Queue<Slot> resetSlots = new();
        private readonly HashSet<Slot> InvolvedSlots = new();

        //不能改成优先级队列 因为在遍历时每个Slot的可能性会发生变化
        public List<Slot> needCollapseSlots = new List<Slot>();

        private Stack<Slot> PropageteStack = new Stack<Slot>();

        public void WFC()
        {
            Reset();
            CollapseAndPropagate();
            UpdateModule();
        }

        private void Reset()
        {
            while (resetSlots.Count > 0)
            {
                Slot slot = resetSlots.Dequeue();
                InvolvedSlots.Add(slot);

                var neighborCubes = slot.SubQuadCube.NeighborCubes;
                foreach (var neighborCube in neighborCubes)
                {
                    if (neighborCube != null && neighborCube.IsActive() && !InvolvedSlots.Contains(neighborCube.Slot))
                    {
                        neighborCube.Slot.ReSetPossibleModules();
                    }
                }
            }
        }

        private void CollapseAndPropagate()
        {
            needCollapseSlots = InvolvedSlots.ToList();
            try
            {
                needCollapseSlots.Sort((a, b) =>
                    (a.transform.position.x + a.transform.position.y + a.transform.position.z) >
                    (b.transform.position.x + b.transform.position.y + b.transform.position.z)
                        ? 1
                        : -1);
            }
            catch (Exception e)
            {
                Debug.LogError("Sorting failed: " + e.Message);
            }

            Debug.Log(needCollapseSlots.Count);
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
            Debug.Log(collapsingSlot.name+"开始坍缩");
            if (!collapsingSlot) return;
            collapsingSlot.Collapse();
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
                Debug.LogError("邻居Slot " + neighborSlot.name + "约束前有" + countBefore + "种可能性，约束后可能性被约束到0了，将保留默认的0下标模块");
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
            foreach (var slot in InvolvedSlots)
            {
                slot.UpdateModule(slot.ALLPossibleModules[slot.realPossibleIndices[0]]);
            }

            InvolvedSlots.Clear();
        }
    }
}