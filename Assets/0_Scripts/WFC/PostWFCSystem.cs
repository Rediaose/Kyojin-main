using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.ProductionSys;
using UnityEngine;

namespace _0_Scripts.WFC
{
    public class PostWFCSystem : SingletonMono<PostWFCSystem>
    {
        public void PostProcess()
        {
            ProductionManager.Instance.productionRate = GridGenerator.Instance.GetGrid().RoofTops.Count * 0.1f;
        }
    }
}