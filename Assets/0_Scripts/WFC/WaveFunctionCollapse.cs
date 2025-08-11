using System;
using System.Collections.Generic;
using System.Linq;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.Modules;
using UnityEngine;
using Unity.Profiling;


namespace _0_Scripts.WFC
{
    public class WaveFunctionCollapse : SingletonMono<WaveFunctionCollapse>
    {
        public Queue<Slot> resetSlots = new();
        public HashSet<Slot> InvolvedSlots = new();
        public bool isDelete = false;
        private static readonly ProfilerMarker ResetMarker = new ProfilerMarker("Reset");
        private static readonly ProfilerMarker CollapseAndPropagateMarker = new ProfilerMarker("CollapseAndPropagate");
        private static readonly ProfilerMarker UpdateModuleMarker = new ProfilerMarker("UpdateModule");

        //不能改成优先级队列 因为在遍历时每个Slot的可能性会发生变化
        public List<Slot> needCollapseSlots = new List<Slot>();

        private Stack<Slot> PropageteStack = new Stack<Slot>();

        public void WFC()
        {
            Reset();
            CollapseAndPropagate();
            UpdateModule();
        }

        public void Reset()
        {
            using (ResetMarker.Auto())
            {
                // InvolvedSlots = resetSlots.ToHashSet();
                while (resetSlots.Count > 0)
                {
                    Slot slot = resetSlots.Dequeue();
                    // InvolvedSlots.Add(slot);

                    var neighborCubes = slot.SubQuadCube.NeighborCubes;
                    for (int i = 0; i < 6; i++)
                    {
                        if (neighborCubes[i] == null || !neighborCubes[i].IsActive()) continue;
                        if (!slot.IsRealNeighbor(i)) continue;
                        var neighborCube = neighborCubes[i];
                        if (!InvolvedSlots.Contains(neighborCube.Slot) && neighborCube.State != CubeState.Wall)
                        {
                            neighborCube.Slot.ReSetPossibleModules();
                        }
                    }
                }
            }
        }

        public void CollapseAndPropagate()
        {
            using (CollapseAndPropagateMarker.Auto())
            {
                needCollapseSlots = InvolvedSlots.ToList();

                needCollapseSlots.Sort((a, b) =>
                    (a.transform.position.x + a.transform.position.y + a.transform.position.z) <
                    (b.transform.position.x + b.transform.position.y + b.transform.position.z)
                        ? 1
                        : -1);

                while (needCollapseSlots.Count > 0)
                {
                    var collapsingSlot = GetCollapsingSlot();
                    Collapse(collapsingSlot);
                    Propagate(collapsingSlot);
                }
            }
        }

        private Slot GetCollapsingSlot()
        {
            var minPossibleCount = int.MaxValue;
            Slot collapsingSlot = null;

            foreach (var slot in needCollapseSlots)
            {
                //选择可能性最少的
                if (slot.realPossibleIndices.Count > minPossibleCount) continue;
                //如果有多个可能性一样多的 选择Y坐标最大的
                if (slot.realPossibleIndices.Count == minPossibleCount &&
                    slot.SubQuadCube.Y < collapsingSlot.SubQuadCube.Y) continue;
                //如果有多个Y坐标一样大的 选择上半部分激活点数最多的
                if (slot.realPossibleIndices.Count == minPossibleCount &&
                    slot.SubQuadCube.Y == collapsingSlot.SubQuadCube.Y &&
                    slot.SubQuadCube.GetUpperActiveVertexCount() <
                    collapsingSlot.SubQuadCube.GetUpperActiveVertexCount()) continue;
                //如果有多个上半部分激活点数一样多的 选择下半部分激活点数最多的
                if (slot.realPossibleIndices.Count == minPossibleCount &&
                    slot.SubQuadCube.Y == collapsingSlot.SubQuadCube.Y &&
                    slot.SubQuadCube.GetUpperActiveVertexCount() ==
                    collapsingSlot.SubQuadCube.GetUpperActiveVertexCount() && slot.SubQuadCube.ActiveVerticesCount <
                    collapsingSlot.SubQuadCube.ActiveVerticesCount) continue;

                minPossibleCount = slot.realPossibleIndices.Count;
                collapsingSlot = slot;
            }

            return collapsingSlot;
        }

        private void Collapse(Slot collapsingSlot)
        {
            needCollapseSlots.Remove(collapsingSlot);
            if (!collapsingSlot) return;
            collapsingSlot.Collapse();
        }

        private void Constrain(Slot neighborSlot, HashSet<String> possibleSockets, int dirNgb2Curr)
        {
            //如果邻居Slot的可能性已经被约束到1了（不论是坍缩为1还是被约束删减到1） 都不需要再约束了
            if (neighborSlot.realPossibleIndices.Count == 1) return;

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

        public void UpdateModule()
        {
            using (UpdateModuleMarker.Auto())
            {
                foreach (var slot in InvolvedSlots)
                {
                    slot.UpdateModule(slot.ALLPossibleModules[slot.realPossibleIndices[0]]);
                }

                Debug.Log(InvolvedSlots.Count);
                InvolvedSlots.Clear();
                PostWFCSystem.Instance.PostProcess();
            }
        }
    }
}