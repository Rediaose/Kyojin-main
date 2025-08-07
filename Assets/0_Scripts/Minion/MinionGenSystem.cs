using _0_Scripts.BaseClass;
using _0_Scripts.Modules;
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
            archerHeight = archerPrefab.GetComponent<Renderer>().bounds.size.y;
            cannonHeight = cannonPrefab.GetComponent<Renderer>().bounds.size.y;
        }

        public void GenerateArcher(Slot targetSlot)
        {
            if (!ShouldSpawnMinion(targetSlot.transform.position+Vector3.up, 0.4f)) return;
            GameObject minion = Instantiate(archerPrefab, targetSlot.transform);
            minion.transform.localPosition = targetSlot.GetMinionLocalPos() + Vector3.up * (archerHeight * 0.5f);
            float randomY = Random.Range(0f, 360f);
            minion.transform.localRotation = Quaternion.Euler(0f, randomY, 0f);
            minion.name = "ArcherMinion";
            targetSlot.attachedMinion = minion;
        }

        public void GenerateCannon(Slot targetSlot)
        {
            if (!ShouldSpawnMinion(targetSlot.transform.position, 0.6f)) return;
            GameObject minion = Instantiate(cannonPrefab, targetSlot.transform);
            minion.transform.localPosition = targetSlot.GetMinionLocalPos() + Vector3.up * (cannonHeight * 0.5f);
            float randomY = Random.Range(0f, 360f);
            minion.transform.localRotation = Quaternion.Euler(0f, randomY, 0f);
            minion.name = "CannonMinion";
            targetSlot.attachedMinion = minion;
        }

        bool ShouldSpawnMinion(Vector3 worldPos, float possibility)
        {
            Vector3Int cellPos = Vector3Int.FloorToInt(worldPos); // 将 float 转为格子坐标
            int seed = Hash(cellPos);
            Random.InitState(seed);
            return Random.value < possibility;
        }

        int Hash(Vector3Int pos)
        {
            return pos.x * 73856093 ^ pos.y * 19349663 ^ pos.z * 83492791;
        }
    }
}