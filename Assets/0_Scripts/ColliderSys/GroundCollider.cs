using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using UnityEngine;
using Grid = _0_Scripts.GridGen.Grid;

namespace _0_Scripts.ColliderSys
{
    public class GroundCollider : SingletonMono<GroundCollider>
    {
        public Material material;

        private void Start()
        {
            CreateGroundCollider();
        }

        private void CreateGroundCollider()
        {
            var grid = GridGenerator.Instance.GetGrid();
            foreach (var subQuad in grid.SubQuads)
            {
                var vertices = new Vector3[]
                {
                    subQuad.A.CurrPlanePosition,
                    subQuad.B.CurrPlanePosition,
                    subQuad.C.CurrPlanePosition,
                    subQuad.D.CurrPlanePosition
                };
                var triangles = new int[]
                {
                    0, 1, 2,
                    0, 2, 3
                };
                var mesh = new Mesh
                {
                    vertices = vertices,
                    triangles = triangles
                };
                var groundColliderQuad = new GameObject("GroundQuadCollider" + grid.SubQuads.IndexOf(subQuad),
                    typeof(MeshCollider), typeof(GroundColliderQuad), typeof(MeshFilter), typeof(MeshRenderer));
                groundColliderQuad.transform.SetParent(transform);
                groundColliderQuad.transform.localPosition += Vector3.up * 0.5f * Grid.CellHeight;
                groundColliderQuad.GetComponent<MeshCollider>().sharedMesh = mesh;
                groundColliderQuad.GetComponent<MeshFilter>().mesh = mesh;
                groundColliderQuad.GetComponent<GroundColliderQuad>().SubQuad = subQuad;
                groundColliderQuad.layer = LayerMask.NameToLayer("GroundCollider");
                groundColliderQuad.GetComponent<MeshRenderer>().material = material;
            }
        }
    }

    public class GroundColliderQuad : MonoBehaviour
    {
        public SubQuad SubQuad;
    }
}