using ColliderSys;
using GridGen;
using UnityEngine;

namespace ProductionSys
{
    public class ProductionManager : MonoBehaviour
    {
        public float productionValue = 0;
        public float productionRate;
        private float _productionTimer;
        public ProductionValue productionValueUI;

        private WorldMaster _worldMaster;
        private GridGenerator _gridGen;

        private void Awake()
        {
            _worldMaster = GetComponentInParent<WorldMaster>();
            _gridGen = _worldMaster.gridGen;
        }

        // Start is called before the first frame update
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
            _productionTimer += Time.deltaTime;
            if (_productionTimer >= 1f)
            {
                productionValue += productionRate;
                _productionTimer -= 1f;
                productionValueUI.UpdateText(productionValue, productionRate);
            }
        }
    }
}