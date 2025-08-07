using System.Linq;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using UnityEngine;
using Grid = _0_Scripts.GridGen.Grid;

namespace _0_Scripts.ColliderSys
{
    public class SlotColliderSystem : SingletonMono<SlotColliderSystem>
    {
        private string GetSlotColliderName(VertexY vertexY)
        {
            return "SlotCollider_" + vertexY.Name;
        }

        public void CreateSlotCollider(VertexY vertexY)
        {
            GameObject slotCollider = new GameObject(GetSlotColliderName(vertexY));
            slotCollider.transform.SetParent(transform);
            slotCollider.transform.position = vertexY.WorldPosition;

            //分别创建顶部、底部和侧面碰撞面
            GameObject topCollider =
                new GameObject("Top_To_" + (vertexY.Y + 1), typeof(SlotCollider), typeof(MeshCollider));
            topCollider.transform.SetParent(slotCollider.transform);
            topCollider.transform.localPosition = Vector3.up * Grid.CellHeight * 0.5f;
            topCollider.GetComponent<MeshCollider>().sharedMesh = vertexY.CreateUpMesh();
            topCollider.GetComponent<SlotCollider>().VertexY = vertexY;
            topCollider.GetComponent<SlotCollider>().NeighborVertexY = vertexY.Vertex.VertexYs[vertexY.Y + 1];
            topCollider.layer = LayerMask.NameToLayer("SlotCollider");

            GameObject bottomCollider = new GameObject("Bottom_To_" + (vertexY.Y - 1), typeof(SlotCollider),
                typeof(MeshCollider));
            bottomCollider.transform.SetParent(slotCollider.transform);
            bottomCollider.transform.localPosition = Vector3.down * Grid.CellHeight * 0.5f;
            bottomCollider.GetComponent<MeshCollider>().sharedMesh = vertexY.CreateUpMesh();
            bottomCollider.GetComponent<SlotCollider>().NeighborVertexY = vertexY.Vertex.VertexYs[vertexY.Y - 1];
            bottomCollider.GetComponent<SlotCollider>().VertexY = vertexY;
            //底部的三角形朝向需要反转
            bottomCollider.GetComponent<MeshCollider>().sharedMesh.triangles = bottomCollider
                .GetComponent<MeshCollider>().sharedMesh.triangles.Reverse().ToArray();
            bottomCollider.layer = LayerMask.NameToLayer("SlotCollider");

            var (meshs, neighbors) = vertexY.CreateSideMesh();
            for (int i = 0; i < meshs.Count; i++)
            {
                GameObject sideCollider = new GameObject("Side_To_" + neighbors[i].Name, typeof(SlotCollider),
                    typeof(MeshCollider));
                sideCollider.transform.SetParent(slotCollider.transform);
                sideCollider.transform.localPosition = Vector3.up * Grid.CellHeight * 0.5f;
                sideCollider.GetComponent<MeshCollider>().sharedMesh = meshs[i];
                sideCollider.GetComponent<SlotCollider>().VertexY = vertexY;
                sideCollider.GetComponent<SlotCollider>().NeighborVertexY = neighbors[i];
                sideCollider.layer = LayerMask.NameToLayer("SlotCollider");
            }
        }

        public void DestroyCollider(VertexY vertexY)
        {
            var trans = transform.Find(GetSlotColliderName(vertexY));
            if (trans == null) return;
            Destroy(trans.gameObject);
            Resources.UnloadUnusedAssets();
        }
    }

    public class SlotCollider : MonoBehaviour
    {
        public VertexY VertexY;
        public VertexY NeighborVertexY;
    }
}