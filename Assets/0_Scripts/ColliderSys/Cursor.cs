using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.ProductionSys;
using UnityEngine;
using Grid = _0_Scripts.GridGen.Grid;

namespace _0_Scripts.ColliderSys
{
    public class Cursor : SingletonMono<Cursor>
    {
        public Material activeMaterial;
        public Material inactiveMaterial;
        public bool canCreate = false;

        private MeshFilter _meshFilter;
        private MeshRenderer _meshRenderer;

        protected override void Awake()
        {
            base.Awake();
            transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            _meshFilter = GetComponent<MeshFilter>();
            _meshRenderer = GetComponent<MeshRenderer>();
        }

        public void UpdateCursor(RaycastHit hit, RayHitType hitType, VertexY selected, VertexY target)
        {
            if (hitType == RayHitType.None) return;

            _meshFilter.mesh.Clear();
            if (hitType == RayHitType.Ground)
            {
                _meshFilter.mesh = target.CreateUpMesh();
                //对地面做特殊处理 避免重叠
                transform.position = target.WorldPosition + Vector3.down * (Grid.CellHeight * 0.4f);
            }
            else if (hitType == RayHitType.Slot)
            {
                _meshFilter.mesh = hit.transform.gameObject.GetComponent<MeshCollider>().sharedMesh;
                //不知道为啥位置的偏移不一样
                transform.position = selected.WorldPosition + Vector3.up * (Grid.CellHeight * 0.5f);

                //对上下底面做特殊处理 避免重叠
                if (target.Y > selected.Y)
                {
                    transform.position += Vector3.up * (Grid.CellHeight * 0.1f);
                }
                else if (target.Y < selected.Y)
                {
                    transform.position -= Vector3.up * (Grid.CellHeight * 0.1f);
                }
            }
        }

        public void UpdateState(VertexY target)
        {
            if (ProductionManager.Instance == null)
            {
                Debug.LogWarning("ProductionManager.Instance is null");
            }
            if(target== null)
            {
                Debug.LogWarning("Target VertexY is null");
            }
            
            canCreate = ProductionManager.Instance.productionValue < target.Vertex.Price ? false : target.CanActivate;

            if (!canCreate && _meshRenderer.sharedMaterial != inactiveMaterial)
            {
                _meshRenderer.sharedMaterial = inactiveMaterial;
            }
            else if (canCreate && _meshRenderer.sharedMaterial != activeMaterial)
            {
                _meshRenderer.sharedMaterial = activeMaterial;
            }
        }
    }
}