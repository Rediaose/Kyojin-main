using System.Collections.Generic;
using UnityEngine;


namespace Modules
{
    [System.Serializable]
    public class Module
    {
        public byte Bit;
        public string[] Sockets = new string[6];
        public Mesh Mesh;
        public int Rotation;
        public bool Flip;
        public Material[] materials;

        public Module(byte bit, string[] sockets, Mesh mesh,Material[] materials, int rotation, bool flip)
        {
            Bit = bit;
            Sockets = sockets;
            Mesh = mesh;
            this.materials = materials;
            Rotation = rotation;
            Flip = flip;
        }

        public override string ToString()
        {
            return Bit + "_" + Sockets[0] + Sockets[1] + Sockets[2] + Sockets[3] + Sockets[4] + Sockets[5];
        }
    }
}