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
        private GameObject _module;
        private GridGenerator _gridGen;
        private string _baseName;
        private WaveFunctionCollapse _waveFunctionCollapse;

        public Material material;

        private void Awake()
        {
            _module = new GameObject("Module", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            _module.transform.SetParent(transform);
            _module.transform.localPosition = Vector3.zero;
            _gridGen = FindAnyObjectByType<GridGenerator>();
            transform.SetParent(_gridGen.transform);
            _waveFunctionCollapse = GetComponentInParent<WorldMaster>().waveFunctionCollapse;
            GridGenerator.Slots.Add(this);
        }

        public void Initialize(SubQuadCube subQuadCube, Material material)
        {
            SubQuadCube = subQuadCube;
            transform.position = SubQuadCube.CenterPosition;
            _baseName = _gridGen.GetGrid().SubQuads.IndexOf(SubQuadCube.SubQuad) + "_" + SubQuadCube.Y;

            for (int i = 0; i < 6; i++)
            {
                possibleSocketsAllDir.Add(new HashSet<string>());
            }

            ReSetPossibleModules();
            this.material = material;
        }

        public void ReSetPossibleModules()
        {
            ALLPossibleModules = ModuleLibrary.GetModules(SubQuadCube.Bit);
            if (ALLPossibleModules.Count <= 0)
            {
                throw new System.Exception(SubQuadCube.Bit + "Module重组时没有找到对应模块");
            }

            realPossibleIndices = Enumerable.Range(0, ALLPossibleModules.Count).ToList();

            _waveFunctionCollapse.resetSlots.Enqueue(this);

            name = Convert.ToString(SubQuadCube.Bit, 2).PadLeft(8, '0') + "_" + _baseName;
        }

        public void UpdateModule(Module module)
        {
            _module.name = module.ToString();
            _module.GetComponent<MeshFilter>().mesh = module.Mesh;
            FlipModule(_module.GetComponent<MeshFilter>().mesh, module.Flip);
            RotateModule(_module.GetComponent<MeshFilter>().mesh, module.Rotation);
            DeformModule(_module.GetComponent<MeshFilter>().mesh, SubQuadCube.SubQuad);
            _module.GetComponent<MeshFilter>().mesh.RecalculateNormals();
            _module.GetComponent<MeshFilter>().mesh.RecalculateBounds();
            _module.GetComponent<MeshRenderer>().material = material;
            _module.GetComponent<MeshCollider>().sharedMesh = _module.GetComponent<MeshFilter>().mesh;
            _module.layer = LayerMask.NameToLayer("ModuleCollider");
        }

        public void Collapse()
        {
            var selectedIndex = realPossibleIndices.Count == 0 ? 0 : realPossibleIndices.Last();
            realPossibleIndices.Clear();
            realPossibleIndices.Add(selectedIndex);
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