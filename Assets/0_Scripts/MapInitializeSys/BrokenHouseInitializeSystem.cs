using System.Collections.Generic;
using _0_Scripts.ColliderSys;
using _0_Scripts.GridGen;
using _0_Scripts.WFC;
using UnityEngine;

namespace _0_Scripts.MapInitializeSys
{
    public class BrokenHouseInitializeSystem : MonoBehaviour
    {
        [Header("基础参数")] [Tooltip("区域边界阈值")] public float zoneBorderThreshold = 2f;
        [Tooltip("区域内部阈值")] public float zoneInnerThreshold = 2f;
        [Tooltip("区域边界有房屋的概率")] public float houseProbability = 0.2f;
        [Tooltip("区域内有地基的概率")] public float foundationProbability = 0.8f;
        [Tooltip("中心空地半径")] public float centerRadius = 5f;

        [Header("噪声参数")] [Tooltip("噪声频率")] public float noiseFreq = 0.1f;
        [Tooltip("噪声振幅")] public float noiseAmplitude = 2f;
        [Tooltip("噪声值域偏移")] public float valueOffset = 0.6f;

        // Start is called before the first frame update
        void Start()
        {
            var grid = GridGenerator.Instance.GetGrid();
            var involvedSubQuadCubes = new HashSet<SubQuadCube>();
            var centerSubQuadCubes = new HashSet<SubQuadCube>();
            var xOffset = Random.value;
            var yOffset = Random.value;
            foreach (var vertex in grid.Vertices)
            {
                if (vertex.CurrPlanePosition.sqrMagnitude < centerRadius * centerRadius)
                {
                    for (int i = 1; i <= 2; i++)
                    {
                        vertex.VertexYs[i].IsActive = true;
                        if (vertex.VertexYs[i].IsActive)
                            SlotColliderSystem.Instance.CreateSlotCollider(vertex.VertexYs[i]);
                        foreach (var subQuadCube in vertex.VertexYs[i].SubQuadCubes)
                        {
                            centerSubQuadCubes.Add(subQuadCube);
                        }
                    }
                    continue;
                }

                var wallRadius = WallInitializeSystem.Instance.radius;
                if (vertex.CurrPlanePosition.sqrMagnitude > wallRadius * (wallRadius + 2))
                    continue;

                float noiseValue = Mathf.PerlinNoise(
                    vertex.CurrPlanePosition.x * noiseFreq + xOffset,
                    vertex.CurrPlanePosition.z * noiseFreq + yOffset
                ) * noiseAmplitude + valueOffset;
                if (noiseValue > zoneInnerThreshold)
                {
                    if (Random.value < foundationProbability)
                    {
                        vertex.VertexYs[1].IsActive = true;
                        if (vertex.VertexYs[1].IsActive)
                            SlotColliderSystem.Instance.CreateSlotCollider(vertex.VertexYs[1]);
                        foreach (var subQuadCube in vertex.VertexYs[1].SubQuadCubes)
                        {
                            involvedSubQuadCubes.Add(subQuadCube);
                        }
                    }
                }
                else if (noiseValue > zoneBorderThreshold)
                {
                    vertex.VertexYs[1].IsActive = true;
                    if (vertex.VertexYs[1].IsActive)
                        SlotColliderSystem.Instance.CreateSlotCollider(vertex.VertexYs[1]);
                    foreach (var subQuadCube in vertex.VertexYs[1].SubQuadCubes)
                    {
                        involvedSubQuadCubes.Add(subQuadCube);
                    }

                    if (Random.value < houseProbability)
                    {
                        vertex.VertexYs[2].IsActive = true;
                        if (vertex.VertexYs[2].IsActive)
                            SlotColliderSystem.Instance.CreateSlotCollider(vertex.VertexYs[2]);
                        foreach (var subQuadCube in vertex.VertexYs[2].SubQuadCubes)
                        {
                            involvedSubQuadCubes.Add(subQuadCube);
                        }
                    }
                }
            }

            foreach (var subQuadCube in involvedSubQuadCubes)
            {
                subQuadCube.UpdateBit(CubeState.Broken);
            }

            foreach (var subQuadCube in centerSubQuadCubes)
            {
                subQuadCube.UpdateBit();
            }

            WaveFunctionCollapse.Instance.WFC();
        }
    }
}