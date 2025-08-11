using System;
using _0_Scripts.BaseClass;
using _0_Scripts.GridGen;
using _0_Scripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace _0_Scripts.ProductionSys
{
    public class ProductionManager : SingletonMono<ProductionManager>
    {
        public float productionValue = 0;
        public float productionRate;
        private float _productionTimer;

        public event Action<float, float> OnProductionValueChanged;

        // Start is called before the first frame update
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
            _productionTimer += Time.deltaTime;
            if (_productionTimer >= 1)
            {
                productionValue += productionRate;
                _productionTimer -= 1;
                OnProductionValueChanged?.Invoke(productionValue, productionRate);
            }

            if (Input.GetKeyDown(KeyCode.K))
            {
                productionValue *= 10;
                OnProductionValueChanged?.Invoke(productionValue, productionRate);
            }
        }

        public void Build(VertexY targetVertexY)
        {
            productionValue -= targetVertexY.Vertex.Price;
            OnProductionValueChanged?.Invoke(productionValue, productionRate);
        }
    }
}