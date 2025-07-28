using System;
using System.Collections.Generic;
using ColliderSys;
using Modules;
using UnityEditor;
using UnityEngine;
using WFC;
using Random = UnityEngine.Random;

namespace GridGen
{
    public class GridGenerator : MonoBehaviour
    {
        [SerializeField] private int radius = 5;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private int relaxTimes = 120;
        [SerializeField] private float cellHeight = 0.5f;
        [SerializeField] private int height = 3;
        [SerializeField] public ModuleLibrary moduleLibrary;
        [SerializeField] public ModuleLibrary wallModuleLibrary;

        private Grid _grid;
        private WorldMaster _worldMaster;
        private WaveFunctionCollapse _waveFunctionCollapse;
        private SlotColliderSystem _slotCollider;


        private void Awake()
        {
            _grid = new Grid(radius, height, cellSize, cellHeight, relaxTimes);
            moduleLibrary = Instantiate(moduleLibrary);
            _worldMaster = GetComponentInParent<WorldMaster>();
            _waveFunctionCollapse = _worldMaster.waveFunctionCollapse;
            _slotCollider = _worldMaster.slotColliderSystem;
        }

        private void Start()
        {
            foreach (var vertex in _grid.Vertices)
            {
                foreach (var vertexY in vertex.VertexYs)
                {
                    if (vertexY.Y == 1 && Random.value <= 0.1)
                    {
                        vertexY.IsActive = true;
                        _slotCollider.CreateSlotCollider(vertexY);
                    }
                }
            }
            
            foreach (var subQuad in _grid.SubQuads)
            {
                foreach (var subQuadCube in subQuad.SubQuadCubes)
                {
                    subQuadCube.UpdateBit();
                }
            }
            
            _waveFunctionCollapse.WFC();
        }

        public Grid GetGrid()
        {
            return _grid;
        }

        private void OnDrawGizmos()
        {
            if (_grid == null) return;

            Gizmos.color = Color.gray;
            foreach (var subQuad in _grid.SubQuads)
            {
                Gizmos.DrawLine(subQuad.A.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up,
                    subQuad.B.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up);
                Gizmos.DrawLine(subQuad.B.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up,
                    subQuad.C.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up);
                Gizmos.DrawLine(subQuad.C.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up,
                    subQuad.D.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up);
                Gizmos.DrawLine(subQuad.D.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up,
                    subQuad.A.CurrPlanePosition + Grid.CellHeight * 0.5f * Vector3.up);
            }
        }
    }
}