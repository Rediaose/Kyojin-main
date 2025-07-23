using System;
using System.Collections.Generic;
using System.Linq;
using GridGen;
using UnityEngine;
using Grid = GridGen.Grid;

namespace Modules
{
    public class Slot : MonoBehaviour
    {
        public List<Module> PossibleModules;
        public SubQuadCube SubQuadCube;
        public GameObject module;

        public Material material;

        // public bool shouldCollapse;
        public int selectedIndex = 0;
        public Module SelectedModule = null;

        private void Awake()
        {
            module = new GameObject("Module", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            module.transform.SetParent(transform);
            module.transform.localPosition = Vector3.zero;
        }

        public void OnSelected()
        {
            Debug.Log("Selected");
        }

        // private void OnDrawGizmos()
        // {
        //     Gizmos.color = Color.red;
        //     Gizmos.DrawSphere(SubQuadCube.VertexYs[0].WorldPosition, 0.1f);
        // }

        public void Initialize(SubQuadCube subQuadCube, Material material)
        {
            SubQuadCube = subQuadCube;
            PossibleModules = ModuleLibrary.GetModules(SubQuadCube.Bit).ToList();
            this.material = material;
            // shouldCollapse = true;
        }

        public void ReSetPossibleModules()
        {
            this.PossibleModules = ModuleLibrary.GetModules(SubQuadCube.Bit).ToList();
            if (this.PossibleModules.Count <= 0)
            {
                throw new System.Exception(SubQuadCube.Bit + "Module重组时没有找到对应模块");
            }

            // shouldCollapse = true;
            selectedIndex = 0;
        }

        public void UpdateModule(Module module)
        {
            this.SelectedModule = module;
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
    }
}