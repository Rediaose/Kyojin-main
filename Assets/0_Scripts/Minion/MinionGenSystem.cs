using _0_Scripts.BaseClass;
using _0_Scripts.Modules;
using _0_Scripts.WFC;
using UnityEngine;

namespace _0_Scripts.Minion
{
    public class MinionGenSystem : SingletonMono<MinionGenSystem>
    {
        public GameObject archerPrefab;
        public GameObject cannonPrefab;
        private float archerHeight;
        private float cannonHeight;

        protected override void Awake()
        {
            base.Awake();
            // archerHeight = archerPrefab.GetComponent<Renderer>().bounds.size.y;
            // cannonHeight = cannonPrefab.GetComponent<Renderer>().bounds.size.y;
            archerHeight = 0;
            cannonHeight = 0;
        }

        public void GenerateArcher(Slot targetSlot)
        {
            if (!ShouldSpawnMinion(targetSlot.transform.position + Vector3.up,
                    0.4f * PostWFCSystem.Instance.GetArea(targetSlot) / 4)) return;
            GameObject minion = Instantiate(archerPrefab, targetSlot.transform);
            minion.transform.localPosition = targetSlot.GetMinionLocalPos() + Vector3.up * (archerHeight * 0.5f);
            float randomY = Random.Range(0f, 360f);
            minion.transform.localRotation = Quaternion.Euler(0f, randomY, 0f);
            minion.name = "ArcherMinion";
            targetSlot.attachedMinion = minion;
            var fireBase = minion.GetComponentInChildren<FireBase>();
            fireBase.subQuadCube = targetSlot.SubQuadCube;
        }

        public void GenerateCannon(Slot targetSlot)
        {
            if (!ShouldSpawnMinion(targetSlot.transform.position, 0.5f)) return;
            GameObject minion = Instantiate(cannonPrefab, targetSlot.transform);
            minion.transform.localPosition = targetSlot.GetMinionLocalPos() + Vector3.up * (cannonHeight * 0.5f);
            float randomY = Random.Range(0f, 360f);
            minion.transform.localRotation = Quaternion.Euler(0f, randomY, 0f);
            minion.name = "CannonMinion";
            targetSlot.attachedMinion = minion;
            var fireBase = minion.GetComponentInChildren<FireBase>();
            fireBase.subQuadCube = targetSlot.SubQuadCube;
        }

        bool ShouldSpawnMinion(Vector3 worldPos, float possibility)
        {
            // Debug.Log($"尝试生成");
            Vector3Int cellPos = Vector3Int.FloorToInt(worldPos); // 将 float 转为格子坐标
            return Hash01(cellPos,0.1f) < possibility;
        }

        // 量化后稳定随机[0,1)
        public float Hash01(Vector3 pos, float cellSize = 1f)
        {
            // 量化到网格
            int xi = Mathf.FloorToInt(pos.x / cellSize);
            int yi = Mathf.FloorToInt(pos.y / cellSize);
            int zi = Mathf.FloorToInt(pos.z / cellSize);

            // 组合哈希
            uint h = Hash32((uint)xi, (uint)yi, (uint)zi);

            // 映射到[0,1)
            return (h & 0x00FFFFFFu) * (1f / 16777216f);
        }

        private uint Hash32(uint x, uint y, uint z)
        {
            uint h = x;
            h = HashStep(h ^ (y * 374761393u));
            h = HashStep(h ^ (z * 668265263u));
            return h;
        }

        private uint HashStep(uint k)
        {
            k ^= k >> 13;
            k *= 1274126177u;
            k ^= k >> 16;
            return k;
        }
    }
}