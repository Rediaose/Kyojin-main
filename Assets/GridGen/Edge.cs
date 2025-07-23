using System;
using System.Collections.Generic;
using System.Linq;

namespace GridGen
{
    public class Edge
    {
        public readonly HashSet<VertexHex> Vertices;
        public readonly HashSet<Triangle> NeighborTriangles;
        public readonly VertexMid Mid;
        
        public Edge(VertexHex a, VertexHex b, Grid grid)
        {
            Vertices = new HashSet<VertexHex> { a, b };
            NeighborTriangles= new HashSet<Triangle>();
            Mid = new VertexMid(this);
            grid.Mids.Add(Mid);
        }
        
        public static Edge FindEdge(VertexHex a, VertexHex b, Grid grid)
        {
            foreach (var edge in grid.Edges)
            {
                if (edge.Vertices.Contains(a) && edge.Vertices.Contains(b))
                {
                    return edge;
                }
            }
            return null;
        }
        
        public void MergeNeighborTriangles(Grid grid)
        {
            if (NeighborTriangles.Count != 2) return;
            foreach (var neighbor in NeighborTriangles)
            {
                foreach (var edge in neighbor.Edges)
                {
                    if (edge != this)
                    {
                        edge.NeighborTriangles.Remove(neighbor);
                    }
                }
            }
            var triangleA = NeighborTriangles.First();
            var triangleB = NeighborTriangles.Last();
            var quad=triangleA.MergeNeighborTriangles(triangleB, grid);
            grid.Quads.Add(quad);
            grid.Edges.Remove(this);
            grid.Mids.Remove(Mid);
        }

        public static void RandomlyMetgeTriangles(Grid grid)
        {
            var edges=new List<Edge>(grid.Edges);
            ShuffleList(edges);
            foreach (var edge in edges)
            {
                if (edge.NeighborTriangles.Count == 2)
                {
                    edge.MergeNeighborTriangles(grid);
                }
            }
        }
        
        // Fisher-Yates 洗牌算法
        public static void ShuffleList<T>(List<T> list)
        {
            Random rng = new Random();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1); // 生成 0 到 n-1 之间的随机索引
                (list[k], list[n]) = (list[n], list[k]);
            }
        }
    }
}
