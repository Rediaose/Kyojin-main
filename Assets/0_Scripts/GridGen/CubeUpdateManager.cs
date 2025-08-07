using System.Collections.Generic;
using _0_Scripts.BaseClass;
using _0_Scripts.Modules;
using _0_Scripts.WFC;

namespace _0_Scripts.GridGen
{
    public class CubeUpdateManager : SingletonMono<CubeUpdateManager>
    {
        private HashSet<SubQuadCube> _cubesToUpdate = new();

        public void MarkForUpdate(SubQuadCube cube)
        {
            _cubesToUpdate.Add(cube);
        }

        public void ProcessUpdates()
        {
            foreach (var cube in _cubesToUpdate)
            {
                cube.UpdateBit();
            }
            _cubesToUpdate.Clear();
            WaveFunctionCollapse.Instance.WFC();
        }
    }
}