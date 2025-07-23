using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GridGen
{
    //最大的顶点类
    public class Vertex
    {
        public CubeCoord CubeCoord;
        public Vector3 CurrPlanePosition;
        public Vector3 Offset = Vector3.zero;
        public int Index;
        public List<VertexY> VertexYs = new List<VertexY>();
        public HashSet<SubQuad> SubQuads = new HashSet<SubQuad>();
        public List<SubQuad> SortedSubQuads = new List<SubQuad>();

        public void Relax()
        {
            CurrPlanePosition = CubeCoord.PlanePosition + Offset;
        }
        
        public void SortSubQuads()
        {
            SortedSubQuads = SubQuads.ToList();
            SortedSubQuads.Sort((a, b) =>
            {
                var dirA = a.GetCenterPosition() - this.CurrPlanePosition;
                var angleA = Mathf.Atan2(dirA.z, dirA.x);
                var dirB = b.GetCenterPosition() - this.CurrPlanePosition;
                var angleB = Mathf.Atan2(dirB.z, dirB.x);
                //顺时针排序
                return angleB.CompareTo(angleA);
            });
        }
    }

//生成对应的六边形坐标的工具类
    public class CubeCoord
    {
        public readonly float Q, R, S;
        public readonly Vector3 PlanePosition;

        public CubeCoord(float q, float r, float s)
        {
            this.Q = q;
            this.R = r;
            this.S = s;
            this.PlanePosition = GetPlanePosition();
        }

        //将六边形坐标转换为世界坐标，这个任务可能很复杂 暂时放到这个类里实现简单的版本
        public Vector3 GetPlanePosition()
        {
            //假设六边形的高度为2（而不是边长） 其中心点所在的位置;
            return new Vector3(Q * Mathf.Sqrt(3) / 2, 0, -R - Q / 2) * Grid.CellSize;
        }

        //考虑一个平着放着的六边形，从正下开始，顺时针编号直到右下
        public static CubeCoord[] Directions = new CubeCoord[]
        {
            new CubeCoord(0, 1, -1), // 正下
            new CubeCoord(-1, 1, 0), // 左下
            new CubeCoord(-1, 0, 1), // 左上
            new CubeCoord(0, -1, 1), // 正上
            new CubeCoord(1, -1, 0), // 右上
            new CubeCoord(1, 0, -1) // 右下
        };

        public static CubeCoord Direction(int directionIdx)
        {
            return CubeCoord.Directions[directionIdx];
        }

        public static CubeCoord operator +(CubeCoord a, CubeCoord b)
        {
            return new CubeCoord(a.Q + b.Q, a.R + b.R, a.S + b.S);
        }

        public static CubeCoord operator *(float k, CubeCoord a)
        {
            return new CubeCoord(k * a.Q, k * a.R, k * a.S);
        }

        public CubeCoord Neighbor(int directionIdx)
        {
            return this + CubeCoord.Direction(directionIdx);
        }

        //生成对应半径的圆环 其坐标是相对于原点的偏移
        public static List<CubeCoord> CubeCoordRing(int radius)
        {
            List<CubeCoord> coords = new List<CubeCoord>();
            if (radius == 0)
            {
                coords.Add(new CubeCoord(0, 0, 0));
                return coords;
            }

            //从4号方块开始，4号往0号方向走就是5号，5号往1号方向走就是0号，依此类推
            CubeCoord coord = radius * CubeCoord.Direction(4);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < radius; j++)
                {
                    coords.Add(coord);
                    coord = coord.Neighbor(i);
                }
            }

            return coords;
        }

        //生成对应半径的圆盘 坐标仍然是相对于原点的偏移
        public static List<CubeCoord> CubeCoordHex()
        {
            List<CubeCoord> coords = new List<CubeCoord>();
            for (int r = 0; r <= Grid.Radius; r++)
            {
                coords.AddRange(CubeCoordRing(r));
            }

            return coords;
        }
    }

//将六边形坐标工具类包装成一个顶点类
    public class VertexHex : Vertex
    {
        public VertexHex(CubeCoord cubeCoord)
        {
            this.CubeCoord = cubeCoord;
            this.CurrPlanePosition = cubeCoord.PlanePosition;
        }

        public static List<VertexHex> Hex()
        {
            var hexes = new List<VertexHex>();
            foreach (CubeCoord coord in CubeCoord.CubeCoordHex())
            {
                hexes.Add(new VertexHex(coord));
            }

            return hexes;
        }

        public static List<VertexHex> GrabRing(int radius, Grid grid)
        {
            if (radius == 0) return grid.Hexes.GetRange(0, 1);
            return grid.Hexes.GetRange(radius * (radius - 1) * 3 + 1, radius * 6);
        }
    }

    public class VertexMid : Vertex
    {
        public VertexMid(Edge edge)
        {
            this.CubeCoord = CalculateMidPointCubeCoord(edge);
            CurrPlanePosition = this.CubeCoord.PlanePosition;
        }

        // 计算Edge中点的CubeCoord
        private static CubeCoord CalculateMidPointCubeCoord(Edge edge)
        {
            CubeCoord midpoint = (float)1 / 2 *
                                 (edge.Vertices.ToArray()[0].CubeCoord + edge.Vertices.ToArray()[1].CubeCoord);

            return midpoint;
        }
    }

    public class VertexCenter : Vertex
    {
    }

    public class VertexTriangleCenter : VertexCenter
    {
        public VertexTriangleCenter(Triangle triangle)
        {
            this.CubeCoord = CalculateTriangleCenter(triangle);
            CurrPlanePosition = this.CubeCoord.PlanePosition;
        }

        // 计算三角形中心的CubeCoord
        private static CubeCoord CalculateTriangleCenter(Triangle triangle)
        {
            CubeCoord center = (float)1 / 3 * (triangle.A.CubeCoord + triangle.B.CubeCoord + triangle.C.CubeCoord);
            return center;
        }
    }

    public class VertexQuadCenter : VertexCenter
    {
        public VertexQuadCenter(Quad quad)
        {
            this.CubeCoord = CalculateQuadCenter(quad);
            CurrPlanePosition = this.CubeCoord.PlanePosition;
        }

        // 计算四边形中心的CubeCoord
        private static CubeCoord CalculateQuadCenter(Quad quad)
        {
            CubeCoord center =
                (float)1 / 4 * (quad.A.CubeCoord + quad.B.CubeCoord + quad.C.CubeCoord + quad.D.CubeCoord);
            return center;
        }
    }

    public class VertexY
    {
        public readonly Vertex Vertex;
        public readonly int Y;
        public readonly string name;
        public readonly Vector3 WorldPosition;
        public List<SubQuadCube> SubQuadCubes = new List<SubQuadCube>();
        public bool IsActive;

        public VertexY(Vertex vertex, int y)
        {
            this.Vertex = vertex;
            this.Y = y;
            name = "VertexY_" + Vertex.Index + "_" + Y;
            this.WorldPosition = vertex.CurrPlanePosition + Vector3.up * y * Grid.CellHeight;
        }

        public void FlipActive()
        {
            IsActive = !IsActive;
            UpdateNeighborCubes();
        }

        public void UpdateNeighborCubes()
        {
            if (Y == 0 || Y == Grid.Height)
            {
                IsActive = false;
            }

            foreach (SubQuadCube subQuadCube in SubQuadCubes)
            {
                subQuadCube.UpdateBit();
            }
        }

        public (List<Mesh>, List<VertexY>) CreateSideMesh()
        {
            List<Mesh> meshes = new List<Mesh>();
            List<VertexY> neighbors = new List<VertexY>();

            var n = Vertex.SortedSubQuads.Count;
            for (int i = 0; i < n; i++)
            {
                List<Vector3> meshVertices = new List<Vector3>();
                List<int> meshTriangles = new List<int>();

                var currSubQuad = Vertex.SortedSubQuads[i];
                var beforeSubQuad = Vertex.SortedSubQuads[(i + n - 1) % n];
                //两个四边形除了该中心点之外另一个共享的点
                Vertex anotherSharePoint = null;
                for (int j = 0; j < 4; j++)
                {
                    if (currSubQuad.Vertices[j] == this.Vertex)
                    {
                        if (beforeSubQuad.Vertices.Contains(currSubQuad.Vertices[(j + 1) % 4]))
                        {
                            anotherSharePoint = currSubQuad.Vertices[(j + 1) % 4];
                        }
                        else
                        {
                            anotherSharePoint = currSubQuad.Vertices[(j + 3) % 4];
                        }
                    }
                }

                neighbors.Add(anotherSharePoint.VertexYs[Y]);
                Vector3 midPoint = (Vertex.CurrPlanePosition + anotherSharePoint.CurrPlanePosition) / 2;

                //坐标的偏移有点不太对 手动上移了一格
                meshVertices.Add(currSubQuad.GetCenterPosition());
                meshVertices.Add(midPoint);
                meshVertices.Add(beforeSubQuad.GetCenterPosition());
                meshVertices.Add(currSubQuad.GetCenterPosition() + Vector3.down * Grid.CellHeight);
                meshVertices.Add(midPoint + Vector3.down * Grid.CellHeight);
                meshVertices.Add(beforeSubQuad.GetCenterPosition() + Vector3.down * Grid.CellHeight);

                for (int j = 0; j < meshVertices.Count; j++)
                {
                    meshVertices[j] -= this.WorldPosition;
                    meshVertices[j] += Vector3.up * Grid.CellHeight * Y;
                }

                meshTriangles.Add(0);
                meshTriangles.Add(1);
                meshTriangles.Add(3);
                meshTriangles.Add(1);
                meshTriangles.Add(4);
                meshTriangles.Add(3);
                meshTriangles.Add(1);
                meshTriangles.Add(2);
                meshTriangles.Add(5);
                meshTriangles.Add(1);
                meshTriangles.Add(5);
                meshTriangles.Add(4);

                Mesh mesh = new Mesh
                {
                    vertices = meshVertices.ToArray(),
                    triangles = meshTriangles.ToArray()
                };
                meshes.Add(mesh);
            }

            return (meshes, neighbors);
        }

        public Mesh CreateUpMesh()
        {
            List<Vector3> meshVertices = new List<Vector3>();
            List<int> meshTriangles = new List<int>();
            foreach (var subQuadCube in SubQuadCubes)
            {
                //只在这个立方体的上表面进行遍历
                for (int i = 0; i < 4; i++)
                {
                    if (subQuadCube.VertexYs[i] == this)
                    {
                        var vertexBefore = subQuadCube.VertexYs[(i + 3) % 4];
                        var vertexAfter = subQuadCube.VertexYs[(i + 1) % 4];
                        meshVertices.Add(this.WorldPosition);
                        meshVertices.Add((this.WorldPosition + vertexAfter.WorldPosition) / 2);
                        meshVertices.Add(subQuadCube.CenterPosition + Vector3.up * Grid.CellHeight * 0.5f);
                        meshVertices.Add((this.WorldPosition + vertexBefore.WorldPosition) / 2);
                    }
                }
            }

            //对生成的mesh做局部坐标的变换
            for (int i = 0; i < meshVertices.Count; i++)
            {
                meshVertices[i] -= this.WorldPosition;
            }

            for (int i = 0; i < meshVertices.Count; i += 4)
            {
                meshTriangles.Add(i);
                meshTriangles.Add(i + 1);
                meshTriangles.Add(i + 2);
                meshTriangles.Add(i);
                meshTriangles.Add(i + 2);
                meshTriangles.Add(i + 3);
            }

            Mesh mesh = new Mesh
            {
                vertices = meshVertices.ToArray(),
                triangles = meshTriangles.ToArray()
            };

            return mesh;
        }
    }
}