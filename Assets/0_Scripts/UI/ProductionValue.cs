using System;
using _0_Scripts.ProductionSys;
using TMPro;
using UnityEngine;

namespace _0_Scripts.UI
{
    public class ProductionValue : MonoBehaviour
    {
        public TextMeshProUGUI productionValueText;
        public TextMeshProUGUI productionRateText;

        private void Start()
        {
            ProductionManager.Instance.OnProductionValueChanged+= UpdateText;
        }
        
        private void OnDestroy()
        {
            ProductionManager.Instance.OnProductionValueChanged-= UpdateText;
        }

        private void UpdateText(float productionValue, float productionRate)
        {
            productionValueText.text = $"{productionValue:F1}";
            productionRateText.text = $"+{productionRate:F1}";
        }
    }
}
