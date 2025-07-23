using System;
using GridGen;
using UnityEngine;
using Grid = GridGen.Grid;

namespace ColliderSys
{
    public class Cursor : MonoBehaviour
    {
        private void Awake()
        {
            transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
        }

        public void UpdateCursor(RaycastHit hit, RayHitType hitType, VertexY selected, VertexY target)
        {
            if (hitType == RayHitType.None) return;
            if (hitType == RayHitType.Ground)
            {
                GetComponent<MeshFilter>().mesh.Clear();
                GetComponent<MeshFilter>().mesh = target.CreateUpMesh();
                transform.position = target.WorldPosition + Vector3.down * Grid.CellHeight * 0.5f;
            }
            else if (hitType == RayHitType.Slot)
            {
                GetComponent<MeshFilter>().mesh.Clear();
                GetComponent<MeshFilter>().mesh = hit.transform.gameObject.GetComponent<MeshCollider>().sharedMesh;
                //不知道为啥位置的偏移不一样
                transform.position = selected.WorldPosition+ Vector3.up * Grid.CellHeight * 0.5f;
                
                //对上下底面做特殊处理 避免重叠
                if(target.Y> selected.Y)
                {
                    transform.position += Vector3.up * Grid.CellHeight * 0.1f;
                }
                else if(target.Y < selected.Y)
                {
                    transform.position -= Vector3.up * Grid.CellHeight * 0.1f;
                }
            }
        }
    }
}