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
        private WorldMaster _worldMaster;
        private GridGenerator _gridGenerator;
        private ModuleLibrary _moduleLibrary;

        public static LinkedList<Slot> NeedResetSlots = new LinkedList<Slot>();
        public HashSet<Slot> InvolvedSlots = new HashSet<Slot>();

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            _gridGenerator = _worldMaster.gridGen;
            // _moduleLibrary = Instantiate(_gridGenerator.moduleLibrary);
        }

        public void WFC()
        {
            Reset();
            UpdateModule();
        }

        private bool Reset()
        {
            while (NeedResetSlots.Count > 0)
            {
                Slot currResetSlot = NeedResetSlots.First();
                NeedResetSlots.RemoveFirst();
                Debug.Log(currResetSlot.name + "开始被处理" + "_" + !InvolvedSlots.Contains(currResetSlot));
                if (!currResetSlot || InvolvedSlots.Contains(currResetSlot)) continue;
                Debug.Log(currResetSlot.name + "开始正式被处理");

                var possibleModules = currResetSlot.PossibleModules;
                var neighborCubes = currResetSlot.SubQuadCube.NeighborCubes;

                List<int> possibleModuleIndices = Enumerable.Range(0, currResetSlot.PossibleModules.Count).ToList();

                for (int i = 0; i < neighborCubes.Count; i++)
                {
                    //如果该方向没有邻居，或者邻居还没有坍缩，则不需要参考其各个面的信息
                    if (neighborCubes[i] == null || !neighborCubes[i].Slot ||
                        !InvolvedSlots.Contains(neighborCubes[i].Slot)) continue;

                    //否则找到邻居块与自己相邻的面的索引
                    var j = neighborCubes[i].NeighborCubes.IndexOf(currResetSlot.SubQuadCube);
                    //找到具体的邻居块与自己相邻的边
                    var neighborSocket = neighborCubes[i].Slot.PossibleModules[neighborCubes[i].Slot.selectedIndex]
                        .Sockets[j];
                    Debug.Log(currResetSlot.name + "的" + i + "号已坍缩邻居是" +
                              neighborCubes[i].Slot.name + ",相邻边是" + neighborSocket);

                    Debug.Log("移除前有" + possibleModuleIndices.Count + "个模块分别为：" +
                              string.Join(",", currResetSlot.PossibleModules) + "的" +
                              string.Join(",", possibleModuleIndices));
                    possibleModuleIndices.RemoveAll(idx =>
                        currResetSlot.PossibleModules[idx].Sockets[i] != neighborSocket);
                    Debug.Log("移除后有" + possibleModuleIndices.Count + "个模块分别为：" +
                              string.Join(",", currResetSlot.PossibleModules) + "的" +
                              string.Join(",", possibleModuleIndices));
                }


                // var originalModule = currResetSlot.PossibleModules[currResetSlot.selectedIndex];

                for (int i = possibleModuleIndices.Count - 1; i >= 0; i--)
                {
                    InvolvedSlots.Add(currResetSlot);

                    currResetSlot.selectedIndex = possibleModuleIndices[i];

                    var newSelectedModule = currResetSlot.PossibleModules[currResetSlot.selectedIndex];
                    Debug.Log("从" + possibleModuleIndices.Count + "个模块分别为：" +
                              string.Join(",", currResetSlot.PossibleModules) + "的" +
                              string.Join(",", possibleModuleIndices) + "中选出了" + newSelectedModule);

                    var num = 0;
                    for (int j = 0; j < neighborCubes.Count; j++)
                    {
                        //如果该方向没有邻居，或者该邻居已经坍缩，则不需要不需要往这个方向传播
                        if (neighborCubes[j] == null || !neighborCubes[j].Slot ||
                            InvolvedSlots.Contains(neighborCubes[j].Slot)) continue;
                        //如果该方向的截面为默认或者保持不变，则也没有必要向这个方向传播
                        // if (newSelectedModule.Sockets[j] == "a" ||
                        //     currResetSlot.SelectedModule != null && newSelectedModule.Sockets[j] ==
                        //     currResetSlot.SelectedModule.Sockets[j]) continue;
                        if (newSelectedModule.Sockets[j] == "a") continue;
                        //否则将变化传播出去
                        Debug.Log(currResetSlot.name + "的" + j + "方向可能发生变化，传播给该方向的邻居" + neighborCubes[j].Slot.name);
                        NeedResetSlots.AddLast(neighborCubes[j].Slot);
                        num++;
                    }

                    if (Reset()) return true;

                    InvolvedSlots.Remove(currResetSlot);
                    for (int j = 0; j < num; j++)
                    {
                        NeedResetSlots.RemoveLast();
                    }
                }

                Debug.LogError(currResetSlot.name + "坍缩失败，回溯");
                NeedResetSlots.AddFirst(currResetSlot);
                return false;


                // //从possibleModules中随机取一个出来
                // currResetSlot.selectedIndex = UnityEngine.Random.Range(0, possibleModules.Count);
                // // Module selectedModule = possibleModules[currResetSlot.selectedIndex];
                // Debug.Log(currResetSlot.name + "坍缩为" + selectedModule);
                //
                //
                // for (int i = 0; i < neighborCubes.Count; i++)
                // {
                //     if (selectedModule.Sockets[i] == "a") continue;
                //     var neighborCube = neighborCubes[i];
                //     if (!neighborCube.Slot) continue;
                //
                //     if (!InvolvedSlots.Contains(neighborCube.Slot)) neighborCube.Slot.ReSetPossibleModules();
                //
                //
                //     var j = neighborCube.NeighborCubes.IndexOf(currResetSlot.SubQuadCube);
                //
                //     Debug.Log(neighborCube.Slot.name + "的" + j + "号邻居是" + currResetSlot.name);
                //
                //
                //     var tmp = neighborCube.Slot.PossibleModules[0];
                //     neighborCube.Slot.PossibleModules.RemoveAll(module =>
                //         module.Sockets[j] != selectedModule.Sockets[i]);
                //     Debug.Log("移除后有" + neighborCube.Slot.PossibleModules.Count + "个模块分别为：" +
                //               string.Join(",", neighborCube.Slot.PossibleModules));
                //     if (neighborCube.Slot.PossibleModules.Count <= 0)
                //     {
                //         neighborCube.Slot.PossibleModules.Add(tmp);
                //         neighborCube.Slot.PossibleModules.Add(tmp);
                //         Debug.Log("被减到0了");
                //     }
                //
                //     NeedResetSlots.Enqueue(neighborCube.Slot);
                //     InvolvedSlots.Add(neighborCube.Slot);
                // }
            }

            return true;
        }

        private void Propagate()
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