using System.Collections.Generic;
using UnityEngine;

namespace GridGen
{
    public class Quad
    {
        public readonly VertexHex A, B, C, D;
        public readonly VertexCenter Center;
        public readonly Edge AB, BC, CD, DA;

        public Quad(VertexHex a, VertexHex b, VertexHex c, VertexHex d, Grid grid)
        {
            A = a;
            B = b;
            C = c;
            D = d;

            AB = Edge.FindEdge(a, b, grid);
            BC = Edge.FindEdge(b, c, grid);
            CD = Edge.FindEdge(c, d, grid);
            DA = Edge.FindEdge(d, a, grid);

            Center = new VertexQuadCenter(this);
            grid.Centers.Add(Center);
        }
        
        public void Subdivide(Grid grid)
        {
            SubQuad quadA = new SubQuad(A, AB.Mid, Center, DA.Mid,grid);
            SubQuad quadB = new SubQuad(B, BC.Mid, Center, AB.Mid,grid);
            SubQuad quadC = new SubQuad(C, CD.Mid, Center, BC.Mid,grid);
            SubQuad quadD = new SubQuad(D, DA.Mid, Center, CD.Mid,grid);
            quadA.NeighborSubQuads[1] = quadB;
            quadA.NeighborSubQuads[2] = quadD;
            quadB.NeighborSubQuads[1] = quadC;
            quadB.NeighborSubQuads[2] = quadA;
            quadC.NeighborSubQuads[1] = quadD;
            quadC.NeighborSubQuads[2] = quadB;
            quadD.NeighborSubQuads[1] = quadA;
            quadD.NeighborSubQuads[2] = quadC;
        }
    }
}