using System.Collections.Generic;
using _0_Scripts.Modules;

namespace _0_Scripts.GridGen
{
    public class Grid
    {
        public static int Radius;
        public static int Height;
        public static float CellSize;
        public static float CellHeight;

        //顶点相关的数据由六边形网格和三角形类各自生成并返回
        public readonly List<VertexHex> Hexes;
        public readonly List<Triangle> Triangles;
        
        public readonly List<VertexMid> Mids = new List<VertexMid>();
        public readonly List<VertexCenter> Centers = new List<VertexCenter>();
        public readonly List<Vertex> Vertices = new List<Vertex>();

        //边相关的数据由这个全局的Grid的类生成，并依靠三角形类填充
        public readonly List<Edge> Edges = new List<Edge>();
        public readonly List<Quad> Quads = new List<Quad>();
        public readonly List<SubQuad> SubQuads = new List<SubQuad>();
        
        //重点要关注的几种模块
        public readonly HashSet<Slot> RoofTops= new HashSet<Slot>();
        public readonly HashSet<Slot> RoofPlatforms= new HashSet<Slot>();
        public readonly HashSet<Slot> PossibleGardens = new HashSet<Slot>();
        public readonly HashSet<Slot> NormalModules = new HashSet<Slot>();
        

        public Grid(int radius, int height, float cellSize, float cellHeight, int relaxTimes)
        {
            Radius = radius;
            Height = height;
            CellSize = cellSize;
            CellHeight = cellHeight;
            Hexes = VertexHex.Hex();
            Triangles = Triangle.TriangleHex(radius, this);
            Edge.RandomlyMergeTriangles(this);

            foreach (var triangle in Triangles)
            {
                triangle.Subdivide(this);
            }

            foreach (var quad in Quads)
            {
                quad.Subdivide(this);
            }

            Vertices.AddRange(Hexes);
            Vertices.AddRange(Mids);
            Vertices.AddRange(Centers);

            for (int i = 0; i < relaxTimes; i++)
            {
                RelaxAllVertices();
            }

            GenVertexYs();
            GenSubQuadCubes();
        }

        public void RelaxAllVertices()
        {
            foreach (var subQuad in SubQuads)
            {
                subQuad.CalculateRelaxOffset();
            }

            foreach (var vertex in Vertices)
            {
                vertex.Relax();
            }
        }

        private void GenVertexYs()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Index = Vertices.IndexOf(vertex);
                for (int i = 0; i < Grid.Height + 1; i++)
                {
                    vertex.VertexYs.Add(new VertexY(vertex, i));
                }
            }
        }

        private void GenSubQuadCubes()
        {
            foreach (var subQuad in SubQuads)
            {
                for (int i = 0; i < Grid.Height; i++)
                {
                    var subQuadCube = new SubQuadCube(subQuad, i);
                    subQuad.SubQuadCubes.Add(subQuadCube);
                    for (int j = 0; j < 8; j++)
                    {
                        subQuadCube.VertexYs[j].SubQuadCubes.Add(subQuadCube);
                    }
                }

                //细分四边形对其顶点的引用关系已在其构造函数中建立，此处是为了反向建立顶点对其所在四边形的引用关系
                for (int i = 0; i < 4; i++)
                {
                    subQuad.Vertices[i].SubQuads.Add(subQuad);
                }
            }

            
            //将顶点所在的四边形按照顺时针方向有序化
            foreach (var vertex in Vertices)
            {
                vertex.SortSubQuads();
            }

            //对原六边形顶点（即对应细分四边形可能为3-6个的顶点） 借助这些顶点引用的有序四边形 构建这些四边形对后方邻居、左方邻居的引用
            foreach (var vertexHex in Hexes)
            {
                var n = vertexHex.SortedSubQuads.Count;
                for (int i = 0; i < n; i++)
                {
                    vertexHex.SortedSubQuads[i].NeighborSubQuads[3] = vertexHex.SortedSubQuads[(i + 1) % n];
                    vertexHex.SortedSubQuads[i].NeighborSubQuads[0] = vertexHex.SortedSubQuads[(i + n - 1) % n];
                }
            }

            foreach (var subQuad in SubQuads)
            {
                foreach (var subQuadCube in subQuad.SubQuadCubes)
                {
                    subQuadCube.SetNeighborCubes();
                }
            }
        }
    }
}