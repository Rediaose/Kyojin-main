using System;
using System.Collections.Generic;
using System.Linq;
using ColliderSys;
using GridGen;
using UnityEngine;
using WFC;
using Grid = GridGen.Grid;

namespace Modules
{
    public class Slot : MonoBehaviour
    {
        public List<Module> ALLPossibleModules;
        public List<int> realPossibleIndices;
        private List<HashSet<String>> possibleSocketsAllDir = new List<HashSet<string>>(6);
        public SubQuadCube SubQuadCube;
        public GameObject module;

        public Material material;

        // public bool shouldCollapse;
        public bool shouldReset = false;

        private void Awake()
        {
            module = new GameObject("Module", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            module.transform.SetParent(transform);
            module.transform.localPosition = Vector3.zero;
            var tmp = GetComponentInParent<WorldMaster>();
            GridGenerator.slots.Add(this);
        }

        public void OnSelected()
        {
            Debug.Log("Selected");
        }

        private void OnDestroy()
        {
            GridGenerator.slots.Remove(this);
            if (WaveFunctionCollapse.resetSlots.Contains(this))
            {
                WaveFunctionCollapse.resetSlots.Remove(this);
            }
        }

        // private void OnDrawGizmos()
        // {
        //     Gizmos.color = Color.red;
        //     Gizmos.DrawSphere(SubQuadCube.VertexYs[0].WorldPosition, 0.1f);
        // }

        public void Initialize(SubQuadCube subQuadCube, Material material)
        {
            SubQuadCube = subQuadCube;
            for (int i = 0; i < 6; i++)
            {
                possibleSocketsAllDir.Add(new HashSet<string>());  // 假设每个 HashSet 预计最多包含 10 个元素
            }
            ReSetPossibleModules();
            this.material = material;
            // shouldCollapse = true;
        }

        public void ReSetPossibleModules()
        {
            ALLPossibleModules = ModuleLibrary.GetModules(SubQuadCube.Bit);
            if (ALLPossibleModules.Count <= 0)
            {
                throw new System.Exception(SubQuadCube.Bit + "Module重组时没有找到对应模块");
            }

            realPossibleIndices = Enumerable.Range(0, ALLPossibleModules.Count).ToList();

            shouldReset = false;

            if (!WaveFunctionCollapse.resetSlots.Contains(this))
            {
                WaveFunctionCollapse.resetSlots.Add(this);
            }
        }

        public void UpdateModule(Module module)
        {
            this.module.name = module.ToString();
            this.module.GetComponent<MeshFilter>().mesh = module.Mesh;
            FlipModule(this.module.GetComponent<MeshFilter>().mesh, module.Flip);
            RotateModule(this.module.GetComponent<MeshFilter>().mesh, module.Rotation);
            DeformModule(this.module.GetComponent<MeshFilter>().mesh, SubQuadCube.SubQuad);
            this.module.GetComponent<MeshFilter>().mesh.RecalculateNormals();
            this.module.GetComponent<MeshFilter>().mesh.RecalculateBounds();
            this.module.GetComponent<MeshRenderer>().material = material;
            this.module.GetComponent<MeshCollider>().sharedMesh = this.module.GetComponent<MeshFilter>().mesh;
            this.module.layer = LayerMask.NameToLayer("ModuleCollider");
        }

        public void Collapse()
        {
            var selectedIndex = realPossibleIndices.Count == 0 ? 0 : realPossibleIndices.Last();
            realPossibleIndices.Clear();
            realPossibleIndices.Add(selectedIndex);
            shouldReset = true;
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
    }
}