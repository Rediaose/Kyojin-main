using System;
using GridGen;
using ProductionSys;
using UnityEngine;
using WFC;

namespace ColliderSys
{
    public class WorldMaster : MonoBehaviour
    {
        public GridGenerator gridGen;
        public ColliderSystem colliderSystem;
        public SlotColliderSystem slotColliderSystem;
        public WaveFunctionCollapse waveFunctionCollapse;
        public ProductionManager productionManager;
    }
}
