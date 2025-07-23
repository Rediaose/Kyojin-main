using GridGen;
using UnityEngine;
using Grid = GridGen.Grid;

namespace ColliderSys
{
    public class GroundCollider : MonoBehaviour
    {
        public void CreateGroundCollider(Grid grid)
        {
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
                    typeof(MeshCollider), typeof(GroundColliderQuad));
                groundColliderQuad.transform.SetParent(transform);
                groundColliderQuad.transform.localPosition += Vector3.up * 0.5f * Grid.CellHeight;
                groundColliderQuad.GetComponent<MeshCollider>().sharedMesh = mesh;
                groundColliderQuad.GetComponent<GroundColliderQuad>().SubQuad = subQuad;
                groundColliderQuad.layer = LayerMask.NameToLayer("GroundCollider");
            }
        }
    }

    public class GroundColliderQuad : MonoBehaviour
    {
        public SubQuad SubQuad;
    }
}