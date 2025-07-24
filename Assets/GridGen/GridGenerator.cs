using System;
using System.Collections.Generic;
using ColliderSys;
using Modules;
using UnityEditor;
using UnityEngine;
using WFC;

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

        private Grid _grid;
        private WorldMaster _worldMaster;
        private WaveFunctionCollapse _waveFunctionCollapse;
        public static List<Slot> slots = new List<Slot>();
        

        private void Awake()
        {
            _grid = new Grid(radius, height, cellSize, cellHeight, relaxTimes);
            moduleLibrary = Instantiate(moduleLibrary);
            _worldMaster = GetComponentInParent<WorldMaster>();
            _waveFunctionCollapse= GetComponentInParent<WaveFunctionCollapse>();
        }
        
        private void Start()
        {
            foreach (var vertex in _grid.Vertices)
            {
                foreach (var vertexY in vertex.VertexYs)
                {
                    vertexY.UpdateNeighborCubes();
                }
            }
        }

        private void Update()
        {
        }

        public Grid GetGrid()
        {
            return _grid;
        }

        private void OnDrawGizmos()
        {
            if (_grid == null) return;

            Gizmos.color = Color.white;
            foreach (var hex in _grid.Hexes)
            {
                // Gizmos.DrawSphere(hex.CurrPlanePosition, cellSize / 12);
            }

            Gizmos.color = Color.gray;
            foreach (var subQuad in _grid.SubQuads)
            {
                Gizmos.DrawLine(subQuad.A.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up, subQuad.B.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up);
                Gizmos.DrawLine(subQuad.B.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up, subQuad.C.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up);
                Gizmos.DrawLine(subQuad.C.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up, subQuad.D.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up);
                Gizmos.DrawLine(subQuad.D.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up, subQuad.A.CurrPlanePosition+Grid.CellHeight*0.5f*Vector3.up);
                foreach (var subQuadCube in subQuad.SubQuadCubes)
                {
                    // Gizmos.DrawLine(subQuadCube.VertexYs[0].WorldPosition, subQuadCube.VertexYs[1].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[1].WorldPosition, subQuadCube.VertexYs[2].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[2].WorldPosition, subQuadCube.VertexYs[3].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[3].WorldPosition, subQuadCube.VertexYs[0].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[4].WorldPosition, subQuadCube.VertexYs[5].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[5].WorldPosition, subQuadCube.VertexYs[6].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[6].WorldPosition, subQuadCube.VertexYs[7].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[7].WorldPosition, subQuadCube.VertexYs[4].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[0].WorldPosition, subQuadCube.VertexYs[4].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[1].WorldPosition, subQuadCube.VertexYs[5].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[2].WorldPosition, subQuadCube.VertexYs[6].WorldPosition);
                    // Gizmos.DrawLine(subQuadCube.VertexYs[3].WorldPosition, subQuadCube.VertexYs[7].WorldPosition);

                    // GUI.color = Color.blue;
                    // Handles.Label(subQuadCube.CenterPosition, Convert.ToString(subQuadCube.Bit, 2).PadLeft(8, '0'));
                }
            }
        }
    }
}