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

        public Module(byte bit, string[] sockets, Mesh mesh, int rotation, bool flip)
        {
            Bit = bit;
            Sockets = sockets;
            Mesh = mesh;
            Rotation = rotation;
            Flip = flip;
        }

        public override string ToString()
        {
            return Bit + "_" + Sockets[0] + Sockets[1] + Sockets[2] + Sockets[3] + Sockets[4] + Sockets[5];
        }
    }
}