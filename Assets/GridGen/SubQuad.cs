using System;
using System.Collections.Generic;
using System.Linq;
using Modules;
using UnityEngine;
using WFC;
using Object = UnityEngine.Object;

namespace GridGen
{
    public class SubQuad
    {
        public readonly VertexHex A;
        public readonly VertexMid B, D;
        public readonly VertexCenter C;
        public readonly Vertex[] Vertices = new Vertex[4];
        public List<SubQuadCube> SubQuadCubes = new List<SubQuadCube>();
        public SubQuad[] NeighborSubQuads = new SubQuad[4];

        public SubQuad(VertexHex a, VertexMid b, VertexCenter c, VertexMid d, Grid grid)
        {
            A = a;
            B = b;
            C = c;
            D = d;
            Vertices[0] = A;
            Vertices[1] = B;
            Vertices[2] = C;
            Vertices[3] = D;
            grid.SubQuads.Add(this);
        }

        public void CalculateRelaxOffset()
        {
            Vector3 center = (A.CurrPlanePosition +
                              B.CurrPlanePosition +
                              C.CurrPlanePosition +
                              D.CurrPlanePosition) / 4f;

            Vector3 vectorA = (A.CurrPlanePosition +
                               Quaternion.AngleAxis(-90, Vector3.up) * (B.CurrPlanePosition - center) +
                               center + Quaternion.AngleAxis(-180, Vector3.up) * (C.CurrPlanePosition - center) +
                               center + Quaternion.AngleAxis(-270, Vector3.up) * (D.CurrPlanePosition - center) +
                               center) / 4f;
            Vector3 vectorB = Quaternion.AngleAxis(90, Vector3.up) * (vectorA - center) + center;
            Vector3 vectorC = Quaternion.AngleAxis(180, Vector3.up) * (vectorA - center) + center;
            Vector3 vectorD = Quaternion.AngleAxis(270, Vector3.up) * (vectorA - center) + center;

            float relaxIndex = 0.1f;
            A.Offset += (vectorA - A.CurrPlanePosition) * relaxIndex;
            B.Offset += (vectorB - B.CurrPlanePosition) * relaxIndex;
            C.Offset += (vectorC - C.CurrPlanePosition) * relaxIndex;
            D.Offset += (vectorD - D.CurrPlanePosition) * relaxIndex;
        }

        public Vector3 GetCenterPosition()
        {
            return (A.CurrPlanePosition + B.CurrPlanePosition + C.CurrPlanePosition + D.CurrPlanePosition) / 4f;
        }
    }

    public class SubQuadCube
    {
        public readonly SubQuad SubQuad;
        public Slot Slot;
        public readonly int Y;
        public readonly VertexY[] VertexYs = new VertexY[8];
        public readonly List<SubQuadCube> NeighborCubes = Enumerable.Repeat<SubQuadCube>(null, 6).ToList();
        public byte Bit = 0;
        public readonly Vector3 CenterPosition;

        public SubQuadCube(SubQuad subQuad, int y)
        {
            this.SubQuad = subQuad;
            this.Y = y;
            this.CenterPosition = subQuad.GetCenterPosition() + Vector3.up * Grid.CellHeight * (y + 0.5f);

            //顶点的定义顺序是顺时针从左下到右下 从上到下
            VertexYs[0] = SubQuad.A.VertexYs[y + 1];
            VertexYs[1] = SubQuad.B.VertexYs[y + 1];
            VertexYs[2] = SubQuad.C.VertexYs[y + 1];
            VertexYs[3] = SubQuad.D.VertexYs[y + 1];
            VertexYs[4] = SubQuad.A.VertexYs[y];
            VertexYs[5] = SubQuad.B.VertexYs[y];
            VertexYs[6] = SubQuad.C.VertexYs[y];
            VertexYs[7] = SubQuad.D.VertexYs[y];
        }

        public void SetNeighborCubes()
        {
            for (int i = 0; i < 4; i++)
            {
                if (SubQuad.NeighborSubQuads[i] != null)
                    NeighborCubes[i] = SubQuad.NeighborSubQuads[i].SubQuadCubes[Y];
            }

            if (Y != Grid.Height - 1)
            {
                NeighborCubes[4] = SubQuad.SubQuadCubes[Y + 1];
            }

            if (Y != 0)
            {
                NeighborCubes[5] = SubQuad.SubQuadCubes[Y - 1];
            }
        }

        public void UpdateBit()
        {
            byte result = 0;
            for (int i = 0; i < VertexYs.Length; i++)
            {
                if (VertexYs[i].IsActive)
                {
                    result += 1;
                }

                if (i < VertexYs.Length - 1)
                    result <<= 1;
            }

            if (result == Bit) return;
            Bit = result;
            UpdateSlot();
        }

        public void UpdateSlot()
        {
            var gridGenTransform = Object.FindAnyObjectByType<GridGenerator>().transform;
            var subQuads = gridGenTransform.GetComponent<GridGenerator>().GetGrid().SubQuads;
            if (!Slot)
            {
                if (Bit != 0 && Bit != 255)
                {
                    Slot = new GameObject("Slot", typeof(Slot)).GetComponent<Slot>();
                    Slot.transform.SetParent(gridGenTransform);
                    Slot.transform.position = CenterPosition;
                    Material newMaterial;
                    if (Y == 0)
                    {
                        newMaterial = Resources.Load<Material>("Material/Slot");
                    }
                    else
                    {
                        newMaterial = Resources.Load<Material>("Material/Slot");
                    }

                    Slot.Initialize(this, newMaterial);
                    Slot.name = Convert.ToString(Bit, 2).PadLeft(8, '0') + "_" + subQuads.IndexOf(this.SubQuad) + "_" +
                                Slot.SubQuadCube.Y;

                    WaveFunctionCollapse.resetSlots.AddFirst(Slot);
                    //先暂时关闭在这里更新的逻辑，更新的逻辑放到波函数坍缩完之后再更新确切的模块
                    // Slot.UpdateModule(Slot.PossibleModules[0]);
                }
            }
            else
            {
                if (Bit is 0 or 255)
                {
                    Object.Destroy(Slot.gameObject);
                    Resources.UnloadUnusedAssets();
                }
                else
                {
                    Slot.name = Convert.ToString(Bit, 2).PadLeft(8, '0') + "_" + subQuads.IndexOf(this.SubQuad) + "_" +
                                Slot.SubQuadCube.Y;
                    Slot.ReSetPossibleModules();
                    WaveFunctionCollapse.resetSlots.AddFirst(Slot);
                    //同样也现在这里关闭更新的逻辑
                    // Slot.UpdateModule(Slot.PossibleModules[0]);
                }
            }
        }

        public bool IsActive()
        {
            return Bit != 0 && Bit != 255;
        }
    }
}