using _0_Scripts.BaseClass;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

namespace _0_Scripts.WFC
{
    public class NavMeshController : SingletonMono<NavMeshController>
    {
        public NavMeshSurface surface;
        private bool _rebuildScheduled = false;

        public void RegisterObstacle(GameObject obj)
        {
            var obstacle = obj.AddComponent<NavMeshObstacle>();
            obstacle.carving = true;
            obstacle.carveOnlyStationary = true;
        }
        
        public void ScheduleRebuildNavMesh(float delay = 0.2f)
        {
            if (_rebuildScheduled) return;

            _rebuildScheduled = true;
            StartCoroutine(RebuildDelayed(delay));
        }

        private IEnumerator RebuildDelayed(float delay)
        {
            yield return new WaitForSeconds(delay);
            surface.BuildNavMesh();
            _rebuildScheduled = false;
        }
    }
}