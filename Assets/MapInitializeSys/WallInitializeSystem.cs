using System;
using System.Collections.Generic;
using ColliderSys;
using GridGen;
using Modules;
using UnityEngine;
using WFC;
using Grid = GridGen.Grid;
using Random = UnityEngine.Random;

namespace MapInitializeSys
{
    public class WallInitializeSystem : MonoBehaviour
    {
        public float radius = 10;
        public int height = 5;
        public int holeCount = 2;
        public float holeWidth = 10; //墙上洞的宽度是用度数来表示的
        public float holeHeight = 3;

        private WorldMaster _worldMaster;
        private GridGenerator _gridGen;
        private Grid _grid;
        private WaveFunctionCollapse _waveFunctionCollapse;
        private SlotColliderSystem _slotCollider;

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            _gridGen = _worldMaster.gridGen;
            _waveFunctionCollapse = _worldMaster.waveFunctionCollapse;
            _slotCollider = _worldMaster.slotColliderSystem;
        }

        // Start is called before the first frame update
        void Start()
        {
            GenerateWall();
        }

        // Update is called once per frame
        void Update()
        {
        }

        private void GenerateWall()
        {
            _grid = _gridGen.GetGrid();
            var sqrRadius = radius * radius;
            var involvedSubQuadCubes = new HashSet<SubQuadCube>();
            var involvedVertices = new List<Vertex>();
            foreach (var vertex in _grid.Vertices)
            {
                if (Mathf.Abs(vertex.CurrPlanePosition.sqrMagnitude - sqrRadius) < 4 * radius)
                {
                    involvedVertices.Add(vertex);
                    foreach (var vertexY in vertex.VertexYs)
                    {
                        if (vertexY.Y != 0 && vertexY.Y < height && !vertexY.IsActive)
                        {
                            vertexY.IsActive = true;
                            _slotCollider.CreateSlotCollider(vertexY);
                            foreach (var subQuadCube in vertexY.SubQuadCubes)
                            {
                                involvedSubQuadCubes.Add(subQuadCube);
                            }
                        }
                    }
                }
            }

            foreach (var subQuadCube in involvedSubQuadCubes)
            {
                foreach (var vertexY in subQuadCube.VertexYs)
                {
                    if (!vertexY.IsActive) vertexY.CanActivate = false;
                }
            }

            GenerateHole(involvedVertices);

            foreach (var subQuadCube in involvedSubQuadCubes)
            {
                subQuadCube.UpdateBit(CubeState.Wall);
            }

            _waveFunctionCollapse.Reset();
            _waveFunctionCollapse.UpdateModule();
        }

        private void GenerateHole(List<Vertex> involvedVertices)
        {
            float[] holeCenterAngles = new float[holeCount];
            for (int i = 0; i < holeCount; i++)
            {
                holeCenterAngles[i] = Random.Range(0, 360);
            }

            foreach (var vertex in involvedVertices)
            {
                var angle = Mathf.Atan2(vertex.CurrPlanePosition.z, vertex.CurrPlanePosition.x) * Mathf.Rad2Deg + 180;
                float minAngleDis = 180;
                foreach (var holeAngle in holeCenterAngles)
                {
                    float diff = Mathf.Abs(holeAngle - angle) % 360; // 获取初始差值
                    diff = diff > 180 ? 360 - diff : diff; // 取较小的角度
                    if (diff < minAngleDis) minAngleDis = diff;
                }

                if (minAngleDis > holeWidth) continue;
                // 门洞在此处的高度用一种二次函数曲线来表示 中心位置高度为holeHeight 最旁边的高度为三分之一的holeHeight
                var currHeight = (int)Mathf.Ceil(holeHeight *
                                                 (3 * holeWidth * holeWidth - 2 * minAngleDis * minAngleDis) /
                                                 (3 * holeWidth * holeWidth));
                for (int i = 0; i < currHeight; i++)
                {
                    vertex.VertexYs[i + 1].IsActive = false;
                    _slotCollider.DestroyCollider(vertex.VertexYs[i + 1]);
                }
            }
        }
    }
}