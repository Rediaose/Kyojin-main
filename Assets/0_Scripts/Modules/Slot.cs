using System;
using System.Collections.Generic;
using System.Linq;
using _0_Scripts.ColliderSys;
using _0_Scripts.GridGen;
using _0_Scripts.Minion;
using _0_Scripts.WFC;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Grid = _0_Scripts.GridGen.Grid;

namespace _0_Scripts.Modules
{
    public class Slot : MonoBehaviour
    {
        public List<Module> ALLPossibleModules;
        public List<int> realPossibleIndices;
        private List<HashSet<String>> possibleSocketsAllDir = new List<HashSet<string>>(6);
        public SubQuadCube SubQuadCube;
        [SerializeField] private GameObject module;
        public GameObject attachedMinion;
        private string _baseName;
        public Material[] materials;
        public int hp = 2;


        private void Awake()
        {
            transform.SetParent(GridGenerator.Instance.transform);
        }

        private void OnDestroy()
        {
            
        }

        public void Initialize(SubQuadCube subQuadCube, CubeState state = CubeState.NoneSpecific)
        {
            SubQuadCube = subQuadCube;
            transform.position = SubQuadCube.CenterPosition;
            _baseName = GridGenerator.Instance.GetGrid().SubQuads.IndexOf(SubQuadCube.SubQuad) + "_" + SubQuadCube.Y;

            for (int i = 0; i < 6; i++)
            {
                possibleSocketsAllDir.Add(new HashSet<string>());
            }

            ReSetPossibleModules(state);
        }

        public void ReSetPossibleModules(CubeState state = CubeState.NoneSpecific)
        {
            GetAllPossibleModules(state);

            if (ALLPossibleModules.Count <= 0)
            {
                throw new System.Exception(SubQuadCube.Bit + "Module重组时没有找到对应模块");
            }

            realPossibleIndices = Enumerable.Range(0, ALLPossibleModules.Count).ToList();

            WaveFunctionCollapse.Instance.resetSlots.Enqueue(this);

            name = Convert.ToString(SubQuadCube.Bit, 2).PadLeft(8, '0') + "_" + _baseName;
        }


        private void GetAllPossibleModules(CubeState state = CubeState.NoneSpecific)
        {
            SubQuadCube.StateChange(state);

            switch (SubQuadCube.State)
            {
                case CubeState.Normal:
                    ALLPossibleModules = GridGenerator.Instance.moduleLibrary.GetModules(SubQuadCube.Bit);
                    if (SubQuadCube.Y <= 3)
                    {
                        SlotManager.Instance.Register(this);
                    }

                    break;
                case CubeState.Broken:
                    ALLPossibleModules = GridGenerator.Instance.brokenModuleLibrary.GetModules(SubQuadCube.Bit);
                    break;
                case CubeState.Wall:
                    ALLPossibleModules = GridGenerator.Instance.wallModuleLibrary.GetModules(SubQuadCube.Bit);
                    break;
            }
        }

        public void UpdateModule(Module module)
        {
            var oldModuleName = this.module.name;
            var oldMaterials = this.module.GetComponent<MeshRenderer>().materials;

            this.module.name = module.ToString();
            this.module.GetComponent<MeshFilter>().mesh = module.Mesh;
            FlipModule(this.module.GetComponent<MeshFilter>().mesh, module.Flip);
            RotateModule(this.module.GetComponent<MeshFilter>().mesh, module.Rotation);
            DeformModule(this.module.GetComponent<MeshFilter>().mesh, SubQuadCube.SubQuad);
            this.module.GetComponent<MeshFilter>().mesh.RecalculateNormals();
            this.module.GetComponent<MeshFilter>().mesh.RecalculateBounds();
            this.module.GetComponent<MeshRenderer>().materials = module.materials;
            materials = module.materials;
            this.module.GetComponent<MeshCollider>().sharedMesh = this.module.GetComponent<MeshFilter>().mesh;
            this.module.layer = LayerMask.NameToLayer("ModuleCollider");
            if (oldModuleName != module.ToString() || oldMaterials != module.materials)
            {
                // Debug.Log($"{name}上原来的{oldModuleName}模块变成了{_module.name}模块");
                TryGenerateMinion();
            }

            // if (SubQuadCube.State == CubeState.Wall || SubQuadCube.State == CubeState.Broken)
            // {
            //     var modifier = _module.AddComponent<NavMeshModifier>();
            //     modifier.overrideArea = true;
            //     modifier.area = 1; // 不可通行区域
            // }

            if (SubQuadCube.State == CubeState.Wall)
            {
                this.module.layer = LayerMask.NameToLayer("Wall");
                NavMeshController.Instance.ScheduleRebuildNavMesh();
            }
            else if (SubQuadCube.State == CubeState.Normal)
            {
                this.module.layer = LayerMask.NameToLayer("Building");
            }
            else if (SubQuadCube.State == CubeState.Broken)
            {
                this.module.layer = LayerMask.NameToLayer("BrokenBuilding");
                NavMeshController.Instance.ScheduleRebuildNavMesh();
            }
        }

        private void TryGenerateMinion()
        {
            if (attachedMinion)
            {
                // Debug.Log($"销毁了原本的{name}上的物体");
                Destroy(attachedMinion);
                // Resources.UnloadUnusedAssets();
            }

            if (IsRoofPlatform())
            {
                MinionGenSystem.Instance.GenerateCannon(this);
            }
            else if (IsWallEdge())
            {
                MinionGenSystem.Instance.GenerateArcher(this);
            }
        }

        public void Collapse()
        {
            // SpecialProcess();
            var selectedIndex = realPossibleIndices.Last();
            realPossibleIndices.Clear();
            realPossibleIndices.Add(selectedIndex);

            if (IsRoofTop()) GridGenerator.Instance.GetGrid().RoofTops.Add(this);
            else GridGenerator.Instance.GetGrid().RoofTops.Remove(this);

            // Debug.Log($"{name}模块从{realPossibleIndices.Count}种可能性坍缩为: {ALLPossibleModules[selectedIndex]}，此时屋顶数量为: {GridGenerator.Instance.GetGrid().RoofTops.Count}");
        }

        private bool IsRoofTop()
        {
            if (SubQuadCube.State == CubeState.Normal)
            {
                foreach (var socket in ALLPossibleModules[realPossibleIndices[0]].Sockets)
                {
                    if (socket == "b" || socket == "c" || socket == "e")
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsRoofPlatform()
        {
            if (SubQuadCube.State == CubeState.Normal)
            {
                if (ALLPossibleModules[realPossibleIndices[0]].Mesh.name == "00001111_eeeeaa")
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsWallEdge()
        {
            if (SubQuadCube.State == CubeState.Normal)
            {
                var meshName = module.GetComponent<MeshFilter>().mesh.name;
                meshName = meshName.Substring(0, meshName.Length - 9);
                //考虑取消在整的城墙平面上生成弓箭手的功能
                if ( /*meshName == "00001111" ||*/
                    meshName == "00001110" || meshName == "00001100" || meshName == "00001000")
                {
                    return true;
                }
            }

            return false;
        }

        private void RotateModule(Mesh mesh, int rotation)
        {
            Vector3[] vertices = mesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Quaternion.AngleAxis(90 * rotation, Vector3.up) * vertices[i];
            }

            mesh.vertices = vertices;
        }

        private void FlipModule(Mesh mesh, bool flip)
        {
            if (flip)
            {
                Vector3[] vertices = mesh.vertices;
                for (int i = 0; i < vertices.Length; i++)
                {
                    vertices[i] = new Vector3(-vertices[i].x, vertices[i].y, vertices[i].z);
                }

                mesh.vertices = vertices;
                //重新计算法线
                mesh.triangles = mesh.triangles.Reverse().ToArray();
            }
        }

        private void DeformModule(Mesh mesh, SubQuad subQuad)
        {
            Vector3[] vertices = mesh.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 adX = Vector3.Lerp(subQuad.A.CurrPlanePosition, subQuad.D.CurrPlanePosition,
                    (vertices[i].x + 0.5f));
                Vector3 bcX = Vector3.Lerp(subQuad.B.CurrPlanePosition, subQuad.C.CurrPlanePosition,
                    (vertices[i].x + 0.5f));
                vertices[i] = Vector3.Lerp(adX, bcX, (vertices[i].z + 0.5f)) +
                    Vector3.up * vertices[i].y * Grid.CellHeight - subQuad.GetCenterPosition();
            }

            mesh.vertices = vertices;
        }

        public List<HashSet<String>> GetPossibleSockets()
        {
            foreach (var possibleSockets in possibleSocketsAllDir)
            {
                possibleSockets.Clear();
            }

            foreach (var possibleIndex in realPossibleIndices)
            {
                for (int i = 0; i < 6; i++)
                {
                    possibleSocketsAllDir[i].Add(ALLPossibleModules[possibleIndex].Sockets[i]);
                }
            }

            return possibleSocketsAllDir;
        }

        public bool IsRealNeighbor(int i)
        {
            var res = false;
            if (i == 0) res = IsAllActive(0, 1, 4, 5);
            else if (i == 1) res = IsAllActive(1, 2, 5, 6);
            else if (i == 2) res = IsAllActive(2, 3, 6, 7);
            else if (i == 3) res = IsAllActive(3, 0, 7, 4);
            else if (i == 4) res = IsAllActive(0, 1, 2, 3);
            else res = IsAllActive(4, 5, 6, 7);
            return res;
        }

        private bool IsAllActive(int i0, int i1, int i2, int i3)
        {
            return SubQuadCube.VertexYs[i0].IsActive ||
                   SubQuadCube.VertexYs[i1].IsActive ||
                   SubQuadCube.VertexYs[i2].IsActive ||
                   SubQuadCube.VertexYs[i3].IsActive;
        }

        private void OnDrawGizmosSelected()
        {
#if UNITY_EDITOR
            // 缓存原始zTest状态
            CompareFunction originalZTest = Handles.zTest;

            // 设置深度测试规则（Always表示永不被遮挡）
            Handles.zTest = CompareFunction.Always;

            // 绘制球体时永不被遮挡
            foreach (var vertexY in SubQuadCube.VertexYs)
            {
                if (vertexY.IsActive)
                {
                    Handles.color = Color.green;
                    Handles.SphereHandleCap(
                        0,
                        vertexY.WorldPosition,
                        Quaternion.identity,
                        0.1f,
                        EventType.Repaint
                    );
                }
                else
                {
                    Handles.color = Color.gray;
                    Handles.SphereHandleCap(
                        0,
                        vertexY.WorldPosition,
                        Quaternion.identity,
                        0.05f,
                        EventType.Repaint
                    );
                }
            }


            // 恢复原始zTest设置
            Handles.zTest = originalZTest;
#endif

            Gizmos.color = Color.white;
            var vertices = SubQuadCube.VertexYs.Select(v => v.WorldPosition).ToArray();
            Gizmos.DrawLine(vertices[0], vertices[1]);
            Gizmos.DrawLine(vertices[1], vertices[2]);
            Gizmos.DrawLine(vertices[2], vertices[3]);
            Gizmos.DrawLine(vertices[3], vertices[0]);
            Gizmos.DrawLine(vertices[4], vertices[5]);
            Gizmos.DrawLine(vertices[5], vertices[6]);
            Gizmos.DrawLine(vertices[6], vertices[7]);
            Gizmos.DrawLine(vertices[7], vertices[4]);
            Gizmos.DrawLine(vertices[0], vertices[4]);
            Gizmos.DrawLine(vertices[1], vertices[5]);
            Gizmos.DrawLine(vertices[2], vertices[6]);
            Gizmos.DrawLine(vertices[3], vertices[7]);
        }

        public Vector3 GetMinionLocalPos()
        {
            if (IsRoofPlatform())
            {
                return Vector3.up * Grid.CellHeight * 0.5f;
            }

            var meshName = ALLPossibleModules[realPossibleIndices[0]].Mesh.name;
            switch (meshName)
            {
                case "00001111":
                    return Vector3.zero;
                case "00001110":
                {
                    //返回激活的三个点的重心坐标
                    var pos = Vector3.zero;
                    for (int i = 0; i < 4; i++)
                    {
                        if (SubQuadCube.VertexYs[i + 4].IsActive)
                            pos += SubQuadCube.VertexYs[i + 4].WorldPosition;
                    }

                    return pos / 3 - transform.position + Vector3.up * Grid.CellHeight * 0.5f;
                }
                case "00001100":
                {
                    //返回激活的三边中点的重心坐标
                    var pos = Vector3.zero;
                    for (int i = 0; i < 4; i++)
                    {
                        if (SubQuadCube.VertexYs[i + 4].IsActive || SubQuadCube.VertexYs[(i + 1) % 4 + 4].IsActive)
                        {
                            pos += (SubQuadCube.VertexYs[i + 4].WorldPosition +
                                    SubQuadCube.VertexYs[(i + 1) % 4 + 4].WorldPosition) * 0.5f;
                        }
                    }

                    return pos / 3 - transform.position + Vector3.up * Grid.CellHeight * 0.5f;
                }
                case "00001000":
                {
                    //返回激活的两边中点的中点坐标
                    var pos = Vector3.zero;
                    for (int i = 0; i < 4; i++)
                    {
                        if (SubQuadCube.VertexYs[i + 4].IsActive || SubQuadCube.VertexYs[(i + 1) % 4 + 4].IsActive)
                        {
                            pos += (SubQuadCube.VertexYs[i + 4].WorldPosition +
                                    SubQuadCube.VertexYs[(i + 1) % 4 + 4].WorldPosition) * 0.5f;
                        }
                    }

                    return pos / 2 - transform.position + Vector3.up * Grid.CellHeight * 0.5f;
                }
                default: return Vector3.negativeInfinity; // 返回一个无效位置
            }
        }

        public void TakeDamage(int amount)
        {
            hp -= amount;
            if (hp <= 0)
            {
                foreach (var vertexY in SubQuadCube.VertexYs)
                {
                    if (!vertexY.IsActive) continue;
                    WaveFunctionCollapse.Instance.isDelete = true;
                    vertexY.IsActive = false;
                    SlotColliderSystem.Instance.DestroyCollider(vertexY);
                    
                    foreach (var cube in vertexY.SubQuadCubes) // 假设有这个列表
                    {
                        CubeUpdateManager.Instance.MarkForUpdate(cube);
                    }
                }
            }
        }
        
        public void ResetForPool()
        {
            // 清除单位
            if (attachedMinion != null)
            {
                Destroy(attachedMinion);
                attachedMinion = null;
            }

            // 清除 module 相关状态
            if (module != null)
            {
                var meshFilter = module.GetComponent<MeshFilter>();
                if (meshFilter != null) meshFilter.mesh = null;

                var meshCollider = module.GetComponent<MeshCollider>();
                if (meshCollider != null) meshCollider.sharedMesh = null;
            }

            // 清除状态字段
            hp = 2;
            SubQuadCube = null;
            ALLPossibleModules?.Clear();
            realPossibleIndices?.Clear();
            for (int i = 0; i < possibleSocketsAllDir.Count; i++)
                possibleSocketsAllDir[i].Clear();

            // 取消注册
            SlotManager.Instance.Unregister(this);

            // 重置 transform
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;

            gameObject.SetActive(false); // 你用对象池通常也会禁用对象
        }
    }
}