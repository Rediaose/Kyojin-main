using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules
{
    [CreateAssetMenu(menuName = "ScriptableObject/ModuleLibrary")]
    public class ModuleLibrary : ScriptableObject
    {
        [SerializeField] private GameObject importedModules;

        private static readonly List<Module>[] _moduleLibrary = new List<Module>[256];

        private void Awake()
        {
            ImportModules();
        }

        public void ImportModules()
        {
            for (int i = 0; i < 256; i++)
            {
                _moduleLibrary[i] = new List<Module>();
            }

            foreach (Transform child in importedModules.transform)
            {
                Mesh mesh = child.GetComponent<MeshFilter>().sharedMesh;
                byte bit = Convert.ToByte(child.name.Substring(0, 8), 2);
                string[] sockets = GetSockets(child);

                //为了调试暂时去掉了所有c的模块
                bool flag = true;
                // foreach (string socket in sockets)
                // {
                //     if (socket == "c")
                //     {
                //         flag = false;
                //         break;
                //     }
                // }

                if (flag)
                {
                    AddTransformedModules(bit, sockets, mesh);
                }
            }
        }

        private (byte, string[]) Rotate(byte bit, string[] sockets, int time)
        {
            int mask = (1 << time) - 1;
            mask |= mask << 4;
            byte rotatedBit = (byte)((bit & mask) << (4 - time) | (bit & ~mask) >> time);
            string[] rotatedSocket = (string[])sockets.Clone();
            for (int i = 0; i < 4; i++)
            {
                rotatedSocket[i] = sockets[(i + 4 - time) % 4];
            }

            // string rotatedStr = "";
            // string originalStr = "";
            // for (int i = 0; i < 6; i++)
            // {
            //     rotatedStr += rotatedSocket[i];
            //     originalStr += sockets[i];
            // }
            return (rotatedBit, rotatedSocket);
        }

        private (byte, string[]) Flip(byte bit, string[] sockets)
        {
            string original = Convert.ToString(bit, 2).PadLeft(8, '0');
            string flippedStrBit = original[3].ToString() + original[2] + original[1] + original[0] + original[7] +
                                   original[6] + original[5] + original[4];
            byte flippedBit = Convert.ToByte(flippedStrBit, 2);
            string[] flippedSocket = (string[])sockets.Clone();
            
            (flippedSocket[0], flippedSocket[2]) = (flippedSocket[2], flippedSocket[0]);
            return (flippedBit, flippedSocket);
        }

        private void AddTransformedModules(byte bit, string[] sockets, Mesh mesh)
        {
            var originalBit = bit;
            // string st = bit + "(" + Convert.ToString(bit, 2).PadLeft(8, '0') + ")[" + string.Join("", sockets) + "]";
            _moduleLibrary[bit].Add(new Module(bit, sockets, mesh, 0, false));
            for (int i = 1; i <= 3; i++)
            {
                var (rotatedBit, rotatedSocket) = Rotate(bit, sockets, i);
                if (rotatedBit == originalBit) break;

                _moduleLibrary[rotatedBit].Add(new Module(rotatedBit, rotatedSocket, mesh, i, false));
                // st += " -> " + rotatedBit + "(" +
                //       Convert.ToString(rotatedBit, 2).PadLeft(8, '0') + ")[" + string.Join("", rotatedSocket) + "]";
            }

            var (flippedBit, flippedSocket) = Flip(originalBit, sockets);
            //如果沿着xoy平面反转后的四次旋转中 有哪一次旋转和最开始的状态重合了 说明这四种旋转已经在上面加入进去了 需要提前返回
            for (int i = 0; i <= 3; i++)
            {
                var (rotatedBit, rotatedSocket) = Rotate(flippedBit, flippedSocket, i);

                if (rotatedBit == originalBit)
                {
                    // Debug.Log(st);
                    return;
                }
            }

            //如果没有提前返回 就加入这四次旋转的结果
            for (int i = 0; i < 4; i++)
            {
                var (rotatedBit, rotatedSocket) = Rotate(flippedBit, flippedSocket, i);

                _moduleLibrary[rotatedBit]
                    .Add(new Module(rotatedBit, rotatedSocket, mesh, i, true));
                // st += " -> " + rotatedBit + "(" +
                //       Convert.ToString(rotatedBit, 2).PadLeft(8, '0') + ")[" + string.Join("", rotatedSocket) + "]";
            }

            // Debug.Log(st);
        }

        public static List<Module> GetModules(byte bit)
        {
            return _moduleLibrary[bit];
        }

        // public List<Module> GetModules(string moduleName)
        // {
        //     return _moduleLibrary[Convert.ToByte(moduleName, 2)];
        // }

        private string[] GetSockets(Transform child)
        {
            string[] sockets = new string[6];
            if (child.name.Length <= 9)
            {
                for (int i = 0; i < 6; i++)
                {
                    sockets[i] = "a";
                }

                return sockets;
            }

            string socketsString = child.name.Substring(9);
            for (int i = 0; i < 6; i++)
            {
                sockets[i] = socketsString.Substring(i, 1);
            }

            return sockets;
        }
    }
}