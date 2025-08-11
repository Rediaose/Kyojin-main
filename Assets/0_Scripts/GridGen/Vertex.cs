using System.Collections.Generic;
using System.Linq;
using _0_Scripts.Modules;
using UnityEngine;

namespace _0_Scripts.GridGen
{
    //最大的顶点类
    public class Vertex
    {
        public CubeCoord CubeCoord;
        public int Price;
        public Vector3 CurrPlanePosition;
        public Vector3 Offset = Vector3.zero;
        public int Index;
        public List<VertexY> VertexYs = new();
        public HashSet<SubQuad> SubQuads = new();
        public List<SubQuad> SortedSubQuads = new();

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

        public void CalculatePrice()
        {
            Price = (int)(0.36f * CurrPlanePosition.magnitude) + 1;
            Price *= 100;
        }
    }

//生成对应的六边形坐标的工具类
    public class CubeCoord
    {
        public readonly float Q, R, S;
        public readonly Vector3 PlanePosition;

        private CubeCoord(float q, float r, float s)
        {
            Q = q;
            R = r;
            S = s;
            PlanePosition = GetPlanePosition();
        }

        //将六边形坐标转换为世界坐标，这个任务可能很复杂 暂时放到这个类里实现简单的版本
        private Vector3 GetPlanePosition()
        {
            //假设六边形的高度为2（而不是边长） 其中心点所在的位置;
            return new Vector3(Q * Mathf.Sqrt(3) / 2, 0, -R - Q / 2) * Grid.CellSize;
        }

        //考虑一个平着放着的六边形，从正下开始，顺时针编号直到右下
        private static readonly CubeCoord[] Directions =
        {
            new(0, 1, -1), // 正下
            new(-1, 1, 0), // 左下
            new(-1, 0, 1), // 左上
            new(0, -1, 1), // 正上
            new(1, -1, 0), // 右上
            new(1, 0, -1) // 右下
        };

        private static CubeCoord Direction(int directionIdx)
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

        private CubeCoord Neighbor(int directionIdx)
        {
            return this + CubeCoord.Direction(directionIdx);
        }

        //生成对应半径的圆环 其坐标是相对于原点的偏移
        private static List<CubeCoord> CubeCoordRing(int radius)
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
        private VertexHex(CubeCoord cubeCoord)
        {
            CubeCoord = cubeCoord;
            CurrPlanePosition = cubeCoord.PlanePosition;
            CalculatePrice();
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
            CubeCoord = CalculateMidPointCubeCoord(edge);
            CurrPlanePosition = CubeCoord.PlanePosition;
            CalculatePrice();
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
            CubeCoord = CalculateTriangleCenter(triangle);
            CurrPlanePosition = CubeCoord.PlanePosition;
            CalculatePrice();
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
            CubeCoord = CalculateQuadCenter(quad);
            CurrPlanePosition = CubeCoord.PlanePosition;
            CalculatePrice();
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
        public readonly string Name;
        public readonly Vector3 WorldPosition;
        public readonly List<SubQuadCube> SubQuadCubes = new();
        private bool _isActive = false;
        public bool CanActivate = true;

        public VertexY(Vertex vertex, int y)
        {
            Vertex = vertex;
            Y = y;
            Name = "VertexY_" + Vertex.Index + "_" + Y;
            WorldPosition = vertex.CurrPlanePosition + Vector3.up * y * Grid.CellHeight;

            if (Y == 0 || Y == Grid.Height)
            {
                CanActivate = false;
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (CanActivate == false)
                {
                    // Debug.Log("顶点" + Name + "不能被激活");
                    return;
                }

                _isActive = value;
                
                //如果该顶点是城墙顶点 并且被取消激活了 那么就加入到破损城墙的列表中
                if(WallManager.Instance.WallVertices.Contains(this)&& !_isActive)
                {
                    WallManager.Instance.Register(this);
                }
                //如果该顶点是城墙节点 并且被重新激活了 那么就从破损城墙的列表中移除
                else if (WallManager.Instance.WallVertices.Contains(this) && _isActive)
                {
                    WallManager.Instance.Unregister(this);
                }
            }
        }

        public void FlipActive()
        {
            IsActive = !_isActive;
            UpdateNeighborCubes();
        }


        public void UpdateNeighborCubes()
        {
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
                    meshVertices[j] -= WorldPosition;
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
                        meshVertices.Add(WorldPosition);
                        meshVertices.Add((WorldPosition + vertexAfter.WorldPosition) / 2);
                        meshVertices.Add(subQuadCube.CenterPosition + Vector3.up * (Grid.CellHeight * 0.5f));
                        meshVertices.Add((WorldPosition + vertexBefore.WorldPosition) / 2);
                    }
                }
            }

            //对生成的mesh做局部坐标的变换
            for (int i = 0; i < meshVertices.Count; i++)
            {
                meshVertices[i] -= WorldPosition;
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