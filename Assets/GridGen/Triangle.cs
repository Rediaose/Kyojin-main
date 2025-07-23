using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GridGen
{
    public class Triangle
    {
        public readonly VertexHex A, B, C;
        public readonly VertexHex[] Vertices;
        public readonly VertexCenter Center;
        public readonly Edge AB, BC, CA;
        public readonly Edge[] Edges;

        public Triangle(VertexHex a, VertexHex b, VertexHex c, Grid grid)
        {
            A = a;
            B = b;
            C = c;
            Vertices = new VertexHex[] { A, B, C };

            AB = Edge.FindEdge(A, B, grid);
            if (AB == null)
            {
                AB = new Edge(A, B, grid);
                grid.Edges.Add(AB);
            }

            AB.NeighborTriangles.Add(this);

            BC = Edge.FindEdge(B, C, grid);
            if (BC == null)
            {
                BC = new Edge(B, C, grid);
                grid.Edges.Add(BC);
            }

            BC.NeighborTriangles.Add(this);

            CA = Edge.FindEdge(C, A, grid);
            if (CA == null)
            {
                CA = new Edge(C, A, grid);
                grid.Edges.Add(CA);
            }

            CA.NeighborTriangles.Add(this);

            this.Edges = new Edge[] { AB, BC, CA };
            this.Center = new VertexTriangleCenter(this);
            grid.Centers.Add(this.Center);
        }

        public static List<Triangle> TriangleRing(int radius, Grid grid)
        {
            var triangles = new List<Triangle>();
            var inner = VertexHex.GrabRing(radius - 1, grid);
            var outer = VertexHex.GrabRing(radius, grid);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < radius; j++)
                {
                    //创建两个顶点在外圈 一个顶点在内圈的三角形
                    VertexHex a = outer[i * radius + j];
                    VertexHex b = outer[(i * radius + j + 1) % outer.Count];
                    VertexHex c = inner[(i * (radius - 1) + j) % inner.Count];
                    triangles.Add(new Triangle(a, b, c, grid));

                    //创建两个顶点在内圈 一个顶点在外圈的三角形
                    if (j > 0)
                    {
                        VertexHex d = inner[i * (radius - 1) + j - 1];
                        triangles.Add(new Triangle(a, c, d, grid));
                    }
                }
            }

            return triangles;
        }

        public static List<Triangle> TriangleHex(int radius, Grid grid)
        {
            var triangles = new List<Triangle>();
            for (int r = 1; r <= radius; r++)
            {
                triangles.AddRange(TriangleRing(r, grid));
            }

            return triangles;
        }

        public bool IsNeighbor(Triangle target)
        {
            var intersection = new HashSet<Edge>(Edges);
            intersection.IntersectWith(target.Edges);
            return intersection.Count == 1;
        }

        public List<Triangle> FindAllNeighbors(Grid grid)
        {
            var neighbors = new List<Triangle>();
            foreach (var triangle in grid.Triangles)
            {
                if (triangle == this) continue;
                if (IsNeighbor(triangle))
                {
                    neighbors.Add(triangle);
                }
            }

            return neighbors;
        }

        //查出两个相邻三角形之间具体是哪条边相邻
        public Edge NeighborEdge(Triangle neighbor)
        {
            var intersection = new HashSet<Edge>(Edges);
            intersection.IntersectWith(neighbor.Edges);
            return intersection.Single();
        }

        //查出两个相邻三角形 自己的哪一个顶点不是公共的
        public VertexHex IsolatedVertexSelf(Triangle neighbor)
        {
            var exception = new HashSet<VertexHex>(Vertices);
            exception.ExceptWith(NeighborEdge(neighbor).Vertices);
            return exception.Single();
        }

        //查出两个相邻三角形 邻居的哪一个顶点不是公共的
        public VertexHex IsolatedVertexNeighbor(Triangle neighbor)
        {
            var exception = new HashSet<VertexHex>(neighbor.Vertices);
            exception.ExceptWith(neighbor.NeighborEdge(this).Vertices);
            return exception.Single();
        }

        //合并两个相邻的三角形，返回一个四边形
        public Quad MergeNeighborTriangles(Triangle neighbor, Grid grid)
        {
            var a = IsolatedVertexSelf(neighbor);
            var b = Vertices[(Array.IndexOf(Vertices, a) + 1) % 3];
            var c = IsolatedVertexNeighbor(neighbor);
            var d = neighbor.Vertices[(Array.IndexOf(neighbor.Vertices, c) + 1) % 3];

            var quad = new Quad(a, b, c, d, grid);
            grid.Triangles.Remove(this);
            grid.Centers.Remove(this.Center);
            grid.Triangles.Remove(neighbor);
            grid.Centers.Remove(neighbor.Center);
            return quad;
        }

        public void Subdivide(Grid grid)
        {
            SubQuad quadA = new SubQuad(A, AB.Mid, Center, CA.Mid, grid);
            SubQuad quadB = new SubQuad(B, BC.Mid, Center, AB.Mid, grid);
            SubQuad quadC = new SubQuad(C, CA.Mid, Center, BC.Mid, grid);
            
            //按照几何关系 四边形的前方和右方邻居引用可以确定 下标的意义分别为前右后左 即从前开始的顺时针方向
            quadA.NeighborSubQuads[1] = quadB;
            quadA.NeighborSubQuads[2] = quadC;
            quadB.NeighborSubQuads[1] = quadC;
            quadB.NeighborSubQuads[2] = quadA;
            quadC.NeighborSubQuads[1] = quadA;
            quadC.NeighborSubQuads[2] = quadB;
        }
    }
}