using System.Collections.Generic;
using _0_Scripts.BaseClass;
using _0_Scripts.ColliderSys;
using _0_Scripts.GridGen;
using _0_Scripts.Modules;
using _0_Scripts.WFC;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _0_Scripts.MapInitializeSys
{
    public class WallInitializeSystem : SingletonMono<WallInitializeSystem>
    {
        public float radius = 10;
        public int height = 5;
        public int holeCount = 2;
        public float holeWidth = 10; //墙上洞的宽度是用度数来表示的
        public float holeHeight = 3;
        public float[] holeCenterAngles; // 存储洞的中心角度

        // Start is called before the first frame update
        void Start()
        {
            GenerateWall();
        }

        private void GenerateWall()
        {
            var grid = GridGenerator.Instance.GetGrid();
            var sqrRadius = radius * radius;
            var involvedSubQuadCubes = new HashSet<SubQuadCube>();
            var involvedVertices = new List<Vertex>();
            foreach (var vertex in grid.Vertices)
            {
                if (Mathf.Abs(vertex.CurrPlanePosition.sqrMagnitude - sqrRadius) < 2 * radius)
                {
                    involvedVertices.Add(vertex);
                    vertex.Price = 10000;
                    foreach (var vertexY in vertex.VertexYs)
                    {
                        if (vertexY.Y != 0 && vertexY.Y < height && !vertexY.IsActive)
                        {
                            vertexY.IsActive = true;
                            WallManager.Instance.WallVertices.Add(vertexY);
                            SlotColliderSystem.Instance.CreateSlotCollider(vertexY);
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

            WaveFunctionCollapse.Instance.Reset();
            WaveFunctionCollapse.Instance.UpdateModule();
        }

        private void GenerateHole(List<Vertex> involvedVertices)
        {
            holeCenterAngles = new float[holeCount];
            float step = 360f / holeCount;
            float jitter = step * 0.25f;

            for (int i = 0; i < holeCount; i++)
            {
                // 基准角度：区间中点
                float baseAngle = (i + 0.5f) * step;

                // 加上随机微扰
                float angle = baseAngle + Random.Range(-jitter, jitter);

                // 保证角度在 [0, 360) 范围内
                if (angle < 0) angle += 360f;
                else if (angle >= 360f) angle -= 360f;

                holeCenterAngles[i] = angle;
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
                var currHeight = (int)Mathf.Floor(holeHeight *
                                                 (3 * holeWidth * holeWidth - 2 * minAngleDis * minAngleDis) /
                                                 (3 * holeWidth * holeWidth));
                for (int i = 0; i < currHeight; i++)
                {
                    vertex.VertexYs[i + 1].IsActive = false;
                    SlotColliderSystem.Instance.DestroyCollider(vertex.VertexYs[i + 1]);
                }
            }
        }
    }
}