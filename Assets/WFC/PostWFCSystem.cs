using System;
using ColliderSys;
using GridGen;
using ProductionSys;
using UnityEngine;

namespace WFC
{
    public class PostWFCSystem : MonoBehaviour
    {
        private WorldMaster _worldMaster;
        private GridGenerator _gridGen;
        private ProductionManager _productionManager;

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            _gridGen = _worldMaster.gridGen;
            _productionManager = _worldMaster.productionManager;
        }

        // Start is called before the first frame update
        void Start()
        {
        
        }

        public void PostProcess()
        {
            _productionManager.productionRate = _gridGen.GetGrid().RoofTops.Count;
            Debug.Log(_productionManager.productionRate);
        }
    }
}
