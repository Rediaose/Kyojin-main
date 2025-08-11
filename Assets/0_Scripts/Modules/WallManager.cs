using System;
using System.Collections.Generic;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.UI;
using UnityEngine;

namespace _0_Scripts.Modules
{
    public class WallManager : SingletonMono<WallManager>
    {
        public HashSet<VertexY> WallVertices = new HashSet<VertexY>();
        private HashSet<VertexY> _brokenWallVertices = new HashSet<VertexY>();
        
        public void Register(VertexY vertexY) => _brokenWallVertices.Add(vertexY);
        public void Unregister(VertexY vertexY)
        {
            _brokenWallVertices.Remove(vertexY);
        }

        private void Update()
        {
            if(Time.timeSinceLevelLoad< 3f) return;
            if(_brokenWallVertices.Count==0) GameOverUI.Instance.ShowGameOver(true);
        }
    }
}